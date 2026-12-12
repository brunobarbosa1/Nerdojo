export const CORES_DE_TAG = [
  { id: 'azul', nome: 'Azul' },
  { id: 'verde', nome: 'Verde' },
  { id: 'ambar', nome: 'Âmbar' },
  { id: 'vermelho', nome: 'Vermelho' },
  { id: 'violeta', nome: 'Violeta' },
  { id: 'rosa', nome: 'Rosa' },
  { id: 'ciano', nome: 'Ciano' },
  { id: 'laranja', nome: 'Laranja' },
] as const;

export type CorDeTag = (typeof CORES_DE_TAG)[number]['id'];
