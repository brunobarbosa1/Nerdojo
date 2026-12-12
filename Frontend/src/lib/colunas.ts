export const COLUNAS = [
  { id: 'QueroAprender', rotulo: 'Quero aprender' },
  { id: 'Estudando', rotulo: 'Estudando' },
  { id: 'Dominei', rotulo: 'Dominei' },
] as const;

export type Coluna = (typeof COLUNAS)[number]['id'];

export const rotuloDaColuna = (coluna: Coluna) => COLUNAS.find(({ id }) => id === coluna)?.rotulo ?? coluna;
