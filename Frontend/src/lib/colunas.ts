export const COLUNAS = [
  { id: 'QueroAprender', rotulo: 'Quero aprender' },
  { id: 'Estudando', rotulo: 'Estudando' },
  { id: 'Dominei', rotulo: 'Dominei' },
] as const;

export type Coluna = (typeof COLUNAS)[number]['id'];
