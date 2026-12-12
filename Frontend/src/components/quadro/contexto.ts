import { createContext, use } from 'react';
import type { Alteracao } from '@/api/alteracoes';
import type { Cartao, CartoesPorColuna, Tag } from '@/api/quadro';

interface ContextoDoQuadro {
  cartoes: CartoesPorColuna;
  tags: Tag[];
  salvando: boolean;
  alterar: (alteracao: Alteracao) => void;
  tagsDoCartao: (cartao: Cartao) => Tag[];
}

export const QuadroContext = createContext<ContextoDoQuadro | null>(null);

export function useQuadro() {
  const contexto = use(QuadroContext);
  if (!contexto) {
    throw new Error('useQuadro só funciona dentro do quadro carregado.');
  }
  return contexto;
}
