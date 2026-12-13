import type { CartoesPorColuna } from '@/api/quadro';
import { COLUNAS, type Coluna } from '@/lib/colunas';

export interface Progresso {
  quantidades: Record<Coluna, number>;
  dominados: number;
  total: number;
  porcentagem: number;
}

export function progressoDe(cartoes: CartoesPorColuna): Progresso {
  const quantidades = {
    QueroAprender: cartoes.QueroAprender.length,
    Estudando: cartoes.Estudando.length,
    Dominei: cartoes.Dominei.length,
  };
  const dominados = quantidades.Dominei;
  const total = COLUNAS.reduce((soma, { id }) => soma + quantidades[id], 0);
  return { quantidades, dominados, total, porcentagem: total === 0 ? 0 : Math.round((dominados / total) * 100) };
}
