import type { Page } from 'playwright';
import type { Ator, Ponto } from './ator.ts';

export interface Cena {
  nome: string;
  aparelho: 'desktop' | 'celular';
  publica?: boolean;
  comGif?: boolean;
  inicioDoCursor?: Ponto;
  atuar: (ator: Ator) => Promise<void>;
}

const VOLTA_DA_PREVIA = 7200;
export const FUSAO = 0.4;

const cartao = (page: Page, titulo: string) => page.locator('[data-peca]', { hasText: titulo });

const DESCANSO_NO_DESKTOP = { x: 720, y: 760 };
const DESCANSO_NO_CELULAR = { x: 320, y: 560 };

export const CENAS: Cena[] = [
  {
    nome: 'quadro',
    aparelho: 'desktop',
    comGif: true,
    inicioDoCursor: DESCANSO_NO_DESKTOP,
    async atuar(ator) {
      await ator.pausar(900);
      await ator.arrastar(cartao(ator.page, 'Verbos irregulares'), cartao(ator.page, 'Reserva de emergência'), 1100);
      await ator.pausar(900);
      await ator.ir(DESCANSO_NO_DESKTOP, 800);
      await ator.pausar(1300);
    },
  },
  {
    nome: 'criar-cartao',
    aparelho: 'desktop',
    inicioDoCursor: DESCANSO_NO_DESKTOP,
    async atuar(ator) {
      const { page } = ator;
      const painel = page.getByRole('dialog');
      await ator.pausar(500);
      await ator.clicar(page.getByRole('button', { name: 'Novo cartão', exact: true }), 550);
      await ator.pausar(350);
      await page.keyboard.type('Termos médicos em inglês', { delay: 38 });
      await ator.clicar(painel.getByRole('combobox'), 400);
      await ator.pausar(600);
      await ator.clicar(page.getByRole('option', { name: /Inglês/ }), 350);
      await ator.pausar(150);
      await ator.clicar(page.getByRole('option', { name: /Medicina/ }), 350);
      await ator.pausar(300);
      await ator.clicar(painel.getByRole('button', { name: 'Criar cartão' }), 450);
      await ator.pausar(250);
      await ator.ir(DESCANSO_NO_DESKTOP, 500);
      await ator.pausar(900);
    },
  },
  {
    nome: 'filtro',
    aparelho: 'desktop',
    inicioDoCursor: DESCANSO_NO_DESKTOP,
    async atuar(ator) {
      const { page } = ator;
      const tag = page.getByRole('option', { name: /Inglês/ });
      await ator.pausar(600);
      await ator.clicar(page.locator('#filtro-de-tags'));
      await ator.pausar(600);
      await ator.clicar(tag, 450);
      await ator.pausar(500);
      await page.keyboard.press('Escape');
      await ator.ir(DESCANSO_NO_DESKTOP, 600);
      await ator.pausar(1800);
    },
  },
  {
    nome: 'entrar',
    aparelho: 'desktop',
    publica: true,
    async atuar(ator) {
      await ator.pausar(VOLTA_DA_PREVIA + FUSAO * 1000);
    },
  },
  {
    nome: 'celular',
    aparelho: 'celular',
    inicioDoCursor: DESCANSO_NO_CELULAR,
    async atuar(ator) {
      const { page } = ator;
      await ator.pausar(500);
      await ator.clicar(page.getByRole('tab', { name: /Estudando/ }), 500);
      await ator.pausar(900);
      await ator.clicar(cartao(page, 'Anatomia do coração'), 450);
      await ator.pausar(1700);
      await ator.clicar(page.getByLabel('Fechar painel'), 450);
      await ator.pausar(450);
      await ator.clicar(page.getByRole('tab', { name: /Quero aprender/ }), 450);
      await ator.pausar(300);
      await ator.ir(DESCANSO_NO_CELULAR, 450);
      await ator.pausar(500);
    },
  },
];
