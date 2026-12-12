const reaisPorProvisorio = new Map<string, string>();
const provisoriosPorReal = new Map<string, string>();
const PREFIXO = 'novo-';
let sequencia = 0;

export const novoIdProvisorio = () => `${PREFIXO}${++sequencia}`;

export function registrarId(provisorio: string, real: string) {
  reaisPorProvisorio.set(provisorio, real);
  provisoriosPorReal.set(real, provisorio);
}

export const idNaTela = (real: string) => provisoriosPorReal.get(real) ?? real;

export const idNaApi = (id: string) => reaisPorProvisorio.get(id) ?? (id.startsWith(PREFIXO) ? null : id);

export async function comIdNaApi(id: string, enviar: (idReal: string) => Promise<void>) {
  const idReal = idNaApi(id);
  if (idReal) {
    await enviar(idReal);
  }
}
