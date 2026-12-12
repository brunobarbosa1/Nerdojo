import { queryOptions } from '@tanstack/react-query';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import type { CorDeTag } from '@/lib/coresDeTag';
import { buscar } from './cliente';
import { idNaTela } from './identidades';

export interface Cartao {
  id: string;
  titulo: string;
  descricao: string | null;
  coluna: Coluna;
  posicao: string;
  tagIds: string[];
  criadoEm: string;
  movidoEm: string;
}

export interface Tag {
  id: string;
  nome: string;
  cor: CorDeTag;
  quantidadeDeCartoes: number;
}

interface QuadroDto {
  colunas: { coluna: Coluna; cartoes: Cartao[] }[];
}

export type CartoesPorColuna = Record<Coluna, Cartao[]>;

export interface Quadro {
  cartoes: CartoesPorColuna;
  tags: Tag[];
}

const emOrdemOrdinal = (a: Cartao, b: Cartao) => (a.posicao < b.posicao ? -1 : 1);

export const cadaColuna = (cartoesDe: (coluna: Coluna) => Cartao[]) =>
  Object.fromEntries(COLUNAS.map(({ id }) => [id, cartoesDe(id)])) as CartoesPorColuna;

async function obterCartoes(signal: AbortSignal) {
  const { colunas } = await buscar<QuadroDto>('/quadro', signal);

  return cadaColuna((coluna) =>
    (colunas.find((dto) => dto.coluna === coluna)?.cartoes ?? [])
      .map((cartao) => ({ ...cartao, id: idNaTela(cartao.id), tagIds: cartao.tagIds.map(idNaTela) }))
      .sort(emOrdemOrdinal),
  );
}

async function obterTags(signal: AbortSignal) {
  const tags = await buscar<Tag[]>('/tags', signal);
  return tags.map((tag) => ({ ...tag, id: idNaTela(tag.id) }));
}

export const consultaDeCartoes = queryOptions({
  queryKey: ['quadro', 'cartoes'],
  queryFn: ({ signal }) => obterCartoes(signal),
});

export const consultaDeTags = queryOptions({
  queryKey: ['quadro', 'tags'],
  queryFn: ({ signal }) => obterTags(signal),
});
