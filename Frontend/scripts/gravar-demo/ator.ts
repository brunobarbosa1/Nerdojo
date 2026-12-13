import { setTimeout as esperar } from 'node:timers/promises';
import type { Locator, Page } from 'playwright';

const QUADRO_DO_CURSOR = 16;
const TEMPO_DO_CLIQUE = 130;

export interface Ponto {
  x: number;
  y: number;
}

function desenharCursor() {
  const cursor = document.createElement('div');
  cursor.style.cssText = `
    position: fixed; inset: 0 auto auto 0; z-index: 2147483647; width: 22px; height: 22px; margin: -11px;
    border-radius: 50%; border: 1.5px solid rgb(255 255 255 / 0.9); background: rgb(110 110 110 / 0.45);
    box-shadow: 0 0 0 1px rgb(0 0 0 / 0.25), 0 2px 6px rgb(0 0 0 / 0.2); pointer-events: none; opacity: 0;
    transition: scale 120ms ease-out, background-color 120ms ease-out;
  `;
  const afundar = (pressionado: boolean) => () => {
    cursor.style.scale = pressionado ? '0.7' : '1';
    cursor.style.backgroundColor = `rgb(110 110 110 / ${pressionado ? 0.75 : 0.45})`;
  };
  const seguir = ({ clientX, clientY }: MouseEvent) => {
    cursor.style.opacity = '1';
    cursor.style.translate = `${clientX}px ${clientY}px`;
  };
  window.addEventListener('mousemove', seguir, { capture: true, passive: true });
  window.addEventListener('mousedown', afundar(true), { capture: true, passive: true });
  window.addEventListener('mouseup', afundar(false), { capture: true, passive: true });
  document.addEventListener('DOMContentLoaded', () => {
    document.documentElement.append(cursor);
  });
}

const suavizar = (parte: number) => (1 - Math.cos(Math.PI * parte)) / 2;

export class Ator {
  readonly page: Page;
  #posicao: Ponto = { x: 0, y: 0 };

  private constructor(page: Page) {
    this.page = page;
  }

  static async entrarEmCena(page: Page) {
    await page.addInitScript(desenharCursor);
    return new Ator(page);
  }

  pausar(tempo: number) {
    return esperar(tempo);
  }

  async aparecerEm(ponto: Ponto) {
    this.#posicao = ponto;
    await this.page.mouse.move(ponto.x, ponto.y);
  }

  async ir(destino: Ponto | Locator, tempo = 600) {
    const { x, y } = 'boundingBox' in destino ? await this.#centroDe(destino) : destino;
    const partida = this.#posicao;
    const passos = Math.round(tempo / QUADRO_DO_CURSOR);
    const inicio = performance.now();
    for (let passo = 1; passo <= passos; passo++) {
      const parte = suavizar(passo / passos);
      await this.page.mouse.move(partida.x + (x - partida.x) * parte, partida.y + (y - partida.y) * parte);
      await esperar(Math.max(0, inicio + passo * QUADRO_DO_CURSOR - performance.now()));
    }
    this.#posicao = { x, y };
  }

  async clicar(alvo: Locator, tempo?: number) {
    await this.ir(alvo, tempo);
    await this.pausar(120);
    await this.page.mouse.down();
    await this.pausar(TEMPO_DO_CLIQUE);
    await this.page.mouse.up();
  }

  async arrastar(alvo: Locator, destino: Locator, tempo: number) {
    await this.ir(alvo);
    await this.pausar(200);
    await this.page.mouse.down();
    await this.pausar(TEMPO_DO_CLIQUE);
    await this.ir(destino, tempo);
    await this.pausar(350);
    await this.page.mouse.up();
  }

  async #centroDe(alvo: Locator): Promise<Ponto> {
    const caixa = await alvo.boundingBox();
    if (!caixa) {
      throw new Error(`Fora da tela: ${alvo.toString()}`);
    }
    return { x: caixa.x + caixa.width / 2, y: caixa.y + caixa.height / 2 };
  }
}
