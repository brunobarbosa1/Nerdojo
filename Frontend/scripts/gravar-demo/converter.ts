import { execFileSync } from 'node:child_process';
import fs from 'node:fs/promises';
import type { Filme } from './captura.ts';
import { FUSAO } from './cenas.ts';

const QUADROS_POR_SEGUNDO = 15;
const TAMANHO_MAXIMO = 3 * 1000 * 1000;
const QUALIDADES = [96, 90, 82, 74];
const CORES_DO_GIF = [256, 128, 64];

const CANDIDATOS = [
  process.env.FFMPEG,
  'ffmpeg',
  '/opt/homebrew/opt/ffmpeg-full/bin/ffmpeg',
  '/usr/local/opt/ffmpeg-full/bin/ffmpeg',
];

const COMO_INSTALAR = `Falta um ffmpeg com suporte a WebP (libwebp).
  macOS:         brew install ffmpeg-full   (o pacote "ffmpeg" do Homebrew vem sem WebP)
  Debian/Ubuntu: sudo apt install ffmpeg
Se ele estiver em outra pasta, informe o caminho na variável FFMPEG.`;

function geraWebp(executavel: string) {
  try {
    const codificadores = execFileSync(executavel, ['-hide_banner', '-encoders'], { encoding: 'utf8', stdio: 'pipe' });
    return codificadores.includes('libwebp_anim');
  } catch {
    return false;
  }
}

export function acharFfmpeg() {
  const achado = CANDIDATOS.find((candidato) => candidato !== undefined && geraWebp(candidato));
  if (!achado) {
    throw new Error(COMO_INSTALAR);
  }
  return achado;
}

function filtroDoLaco(duracao: number, largura: number) {
  const total = Math.floor(duracao * QUADROS_POR_SEGUNDO) / QUADROS_POR_SEGUNDO;
  return [
    `[0:v]fps=${QUADROS_POR_SEGUNDO},scale=${largura}:-2:flags=lanczos,format=gbrp,trim=end=${total},split[a][b]`,
    `[a]trim=start=${FUSAO},setpts=PTS-STARTPTS,fps=${QUADROS_POR_SEGUNDO}[corpo]`,
    `[b]trim=end=${FUSAO},setpts=PTS-STARTPTS,fps=${QUADROS_POR_SEGUNDO}[comeco]`,
    `[corpo][comeco]xfade=transition=fade:duration=${FUSAO}:offset=${total - 2 * FUSAO}`,
  ].join(';');
}

async function caberNoLimite<T>(destino: string, opcoes: T[], gerar: (opcao: T) => void) {
  for (const opcao of opcoes) {
    gerar(opcao);
    const { size } = await fs.stat(destino);
    if (size < TAMANHO_MAXIMO) {
      return size;
    }
  }
  throw new Error(`${destino} passou de 3 MB mesmo na menor qualidade.`);
}

export function converterEmWebp(ffmpeg: string, { lista, duracao }: Filme, largura: number, destino: string) {
  return caberNoLimite(destino, QUALIDADES, (qualidade) => {
    execFileSync(ffmpeg, [
      ...['-hide_banner', '-loglevel', 'error', '-y', '-f', 'concat', '-i', lista],
      ...['-filter_complex', filtroDoLaco(duracao, largura)],
      ...['-c:v', 'libwebp_anim', '-quality', String(qualidade), '-compression_level', '6', '-loop', '0', destino],
    ]);
  });
}

export function converterEmGif(ffmpeg: string, { lista, duracao }: Filme, largura: number, destino: string) {
  return caberNoLimite(destino, CORES_DO_GIF, (cores) => {
    const paleta = `split[c][d];[c]palettegen=max_colors=${cores}[p];[d][p]paletteuse=dither=none:diff_mode=rectangle`;
    execFileSync(ffmpeg, [
      ...['-hide_banner', '-loglevel', 'error', '-y', '-f', 'concat', '-i', lista],
      ...['-filter_complex', `${filtroDoLaco(duracao, largura)},${paleta}`, '-loop', '0', destino],
    ]);
  });
}
