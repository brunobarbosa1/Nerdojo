interface Contagem {
  visiveis: number;
  total: number;
  filtrado: boolean;
}

export function contador({ visiveis, total, filtrado }: Contagem) {
  return filtrado ? `${visiveis} de ${total}` : total;
}
