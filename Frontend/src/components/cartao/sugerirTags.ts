import type { Tag } from '@/api/quadro';
import { CORES_DE_TAG, type CorDeTag } from '@/lib/coresDeTag';
import { contem, mesmaInicial, mesmoNome } from '@/lib/texto';

export function corMenosUsada(tags: Tag[]): CorDeTag {
  const usos = (cor: CorDeTag) => tags.filter((tag) => tag.cor === cor).length;
  return CORES_DE_TAG.map(({ id }) => id).reduce((melhor, cor) => (usos(cor) < usos(melhor) ? cor : melhor));
}

export function sugerirTags(tags: Tag[], aplicadas: Tag[], texto: string) {
  const disponiveis = tags
    .filter((tag) => !aplicadas.some(({ id }) => id === tag.id))
    .sort((a, b) => a.nome.localeCompare(b.nome, 'pt-BR'));
  const queContem = disponiveis.filter(({ nome }) => contem(nome, texto));
  const podeCriar = texto.trim() !== '' && !tags.some(({ nome }) => mesmoNome(nome, texto));
  const parecidas =
    podeCriar && queContem.length === 0 ? disponiveis.filter(({ nome }) => mesmaInicial(nome, texto)) : queContem;

  return { podeCriar, parecidas };
}
