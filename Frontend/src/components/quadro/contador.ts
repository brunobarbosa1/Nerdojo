import type { Coluna } from '@/lib/colunas';
import type { Arrasto } from './AreaDeArrasto';

interface Contagem {
  coluna: Coluna;
  visiveis: number;
  total: number;
  filtrado: boolean;
  arrasto: Arrasto | null;
}

export function contador({ coluna, visiveis, total, filtrado, arrasto }: Contagem) {
  const entrando = Number(arrasto?.destino.coluna === coluna) - Number(arrasto?.origem.coluna === coluna);
  return filtrado ? `${visiveis + entrando} de ${total + entrando}` : total + entrando;
}
