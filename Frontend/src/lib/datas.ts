const formato = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'short', year: 'numeric' });

export function emDiaEMes(iso: string) {
  const partes = new Map(formato.formatToParts(new Date(iso)).map(({ type, value }) => [type, value]));
  const ano = partes.get('year') === String(new Date().getFullYear()) ? '' : ` ${partes.get('year')}`;
  return `${partes.get('day')} ${partes.get('month')?.replace('.', '')}${ano}`;
}
