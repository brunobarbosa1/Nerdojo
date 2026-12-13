import fs from 'node:fs/promises';
import os from 'node:os';
import path from 'node:path';
import { type Browser, type BrowserContextOptions, chromium } from 'playwright';
import { build, preview } from 'vite';
import { Ator } from './ator.ts';
import { capturar } from './captura.ts';
import { CENAS, type Cena } from './cenas.ts';
import { ContaDeDemonstracao } from './conta.ts';
import { acharFfmpeg, converterEmGif, converterEmWebp } from './converter.ts';
import { criarTags, reporCartoes } from './quadro.ts';

const RAIZ = path.resolve(import.meta.dirname, '../..');
const SAIDA = path.join(RAIZ, 'design/animacoes');

const APARELHOS = {
  desktop: { largura: 960, opcoes: { viewport: { width: 1440, height: 900 } } },
  celular: { largura: 360, opcoes: { viewport: { width: 390, height: 844 }, isMobile: true, hasTouch: true } },
} satisfies Record<Cena['aparelho'], { largura: number; opcoes: BrowserContextOptions }>;

const TEMAS = [
  { esquema: 'light', sufixo: '' },
  { esquema: 'dark', sufixo: '-escuro' },
] as const;

async function servirFront(pasta: string) {
  const outDir = path.join(pasta, 'front');
  await build({ root: RAIZ, logLevel: 'error', build: { outDir, emptyOutDir: true } });
  const servidor = await preview({ root: RAIZ, logLevel: 'warn', build: { outDir } });
  const endereco = servidor.resolvedUrls?.local.at(0);
  if (!endereco) {
    throw new Error('O front não subiu.');
  }
  return { servidor, endereco };
}

interface Gravacao {
  navegador: Browser;
  endereco: string;
  conta: ContaDeDemonstracao;
  pasta: string;
}

async function gravar(cena: Cena, esquema: 'light' | 'dark', { navegador, endereco, conta, pasta }: Gravacao) {
  const contexto = await navegador.newContext({
    ...APARELHOS[cena.aparelho].opcoes,
    baseURL: endereco,
    colorScheme: esquema,
    locale: 'pt-BR',
    reducedMotion: 'no-preference',
    ...(!cena.publica && { storageState: await conta.api.storageState() }),
  });
  try {
    const page = await contexto.newPage();
    const ator = await Ator.entrarEmCena(page);
    await page.goto(cena.publica ? '/entrar' : '/');
    await page.locator('[data-peca]').first().waitFor();
    await page.evaluate(() => document.fonts.ready);
    if (cena.inicioDoCursor) {
      await ator.aparecerEm(cena.inicioDoCursor);
    }
    await ator.pausar(1000);
    return await capturar(page, pasta, () => cena.atuar(ator));
  } finally {
    await contexto.close();
  }
}

const ffmpeg = acharFfmpeg();
const navegador = await chromium.launch({
  channel: 'chrome',
  handleSIGINT: false,
  handleSIGTERM: false,
  handleSIGHUP: false,
});
const pasta = await fs.mkdtemp(path.join(os.tmpdir(), 'gravar-demo-'));
const desfazer: (() => Promise<unknown>)[] = [
  () => fs.rm(pasta, { recursive: true, force: true }),
  () => navegador.close(),
];
let encerramento: Promise<void> | undefined;

async function desfazerTudo() {
  for (const passo of desfazer.toReversed()) {
    try {
      await passo();
    } catch (erro) {
      process.exitCode = 1;
      console.error('Falha ao limpar:', erro instanceof Error ? erro.message : erro);
    }
  }
}

const encerrar = () => (encerramento ??= desfazerTudo());

for (const sinal of ['SIGINT', 'SIGTERM', 'SIGHUP'] as const) {
  process.on(sinal, () => {
    void encerrar().then(() => process.exit(130));
  });
}

try {
  const { servidor, endereco } = await servirFront(pasta);
  desfazer.push(() => servidor.close());
  const conta = await ContaDeDemonstracao.preparar();
  desfazer.push(() => conta.descartar());
  await conta.abrir();
  const tags = await criarTags(conta.api);
  await fs.mkdir(SAIDA, { recursive: true });

  for (const cena of CENAS) {
    const { largura } = APARELHOS[cena.aparelho];
    for (const { esquema, sufixo } of TEMAS) {
      const nome = `${cena.nome}${sufixo}`;
      await reporCartoes(conta.api, tags);
      const filme = await gravar(cena, esquema, { navegador, endereco, conta, pasta: path.join(pasta, nome) });
      const tamanho = await converterEmWebp(ffmpeg, filme, largura, path.join(SAIDA, `${nome}.webp`));
      console.log(`${nome}.webp: ${filme.duracao.toFixed(1)} s, ${Math.round(tamanho / 1000)} KB`);
      if (cena.comGif && esquema === 'light') {
        const tamanhoDoGif = await converterEmGif(ffmpeg, filme, largura, path.join(SAIDA, `${nome}.gif`));
        console.log(`${nome}.gif: ${Math.round(tamanhoDoGif / 1000)} KB`);
      }
    }
  }
} finally {
  await encerrar();
}
