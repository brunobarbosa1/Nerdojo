import fs from 'node:fs/promises';
import path from 'node:path';
import type { Page } from 'playwright';

interface Quadro {
  instante: number;
  imagem: Buffer;
}

export interface Filme {
  lista: string;
  duracao: number;
}

export async function capturar(page: Page, pasta: string, atuar: () => Promise<void>): Promise<Filme> {
  const quadros: Quadro[] = [];
  const cdp = await page.context().newCDPSession(page);
  cdp.on('Page.screencastFrame', ({ data, metadata, sessionId }) => {
    quadros.push({ instante: metadata.timestamp ?? Date.now() / 1000, imagem: Buffer.from(data, 'base64') });
    cdp.send('Page.screencastFrameAck', { sessionId }).catch(() => undefined);
  });

  await cdp.send('Page.startScreencast', { format: 'png' });
  const inicio = Date.now() / 1000;
  await atuar();
  const fim = Date.now() / 1000;
  await cdp.send('Page.stopScreencast');
  await cdp.detach();

  await fs.mkdir(pasta, { recursive: true });
  const linhas = quadros.map(({ instante }, indice) => {
    const desde = indice === 0 ? inicio : instante;
    const ate = quadros.at(indice + 1)?.instante ?? fim;
    return `file '${indice}.png'\nduration ${Math.max(0, ate - desde).toFixed(6)}`;
  });
  await Promise.all(quadros.map(({ imagem }, indice) => fs.writeFile(path.join(pasta, `${indice}.png`), imagem)));
  const lista = path.join(pasta, 'quadros.txt');
  await fs.writeFile(lista, `ffconcat version 1.0\n${linhas.join('\n')}\nfile '${quadros.length - 1}.png'\n`);
  return { lista, duracao: fim - inicio };
}
