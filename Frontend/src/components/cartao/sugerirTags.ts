import type { Tag } from '@/api/quadro';
import { CORES_DE_TAG, type CorDeTag } from '@/lib/coresDeTag';

export function corMenosUsada(tags: Tag[]): CorDeTag {
  const usos = (cor: CorDeTag) => tags.filter((tag) => tag.cor === cor).length;
  return CORES_DE_TAG.map(({ id }) => id).reduce((melhor, cor) => (usos(cor) < usos(melhor) ? cor : melhor));
}

export const maisUsadasPrimeiro = (a: Tag, b: Tag) =>
  b.quantidadeDeCartoes - a.quantidadeDeCartoes || a.nome.localeCompare(b.nome, 'pt-BR');
