import type { Coluna } from '@/lib/colunas';

export const ID_DO_FILTRO = 'filtro-de-tags';

export const ID_DO_PRIMEIRO_CARTAO = 'primeiro-cartao';

export const idDoCompositor = (coluna: Coluna) => `novo-cartao-${coluna}`;

export const idDoAtalho = (coluna: Coluna) => `so-o-titulo-${coluna}`;

export const idDoCartao = (cartaoId: string) => `cartao-${cartaoId}`;

export const ID_DO_QUADRO = 'quadro';

export function focarCartao(cartaoId: string) {
  const alvo = document.getElementById(idDoCartao(cartaoId)) ?? document.getElementById(ID_DO_QUADRO);
  alvo?.focus();
}
