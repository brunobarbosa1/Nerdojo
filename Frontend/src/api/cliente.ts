import { z } from 'zod';

const problema = z.object({
  title: z.string().optional(),
  detail: z.string().optional(),
  errors: z.record(z.string(), z.array(z.string())).optional(),
});

const ESPERA_SEM_CABECALHO = 60;

export class ErroDaApi extends Error {
  readonly status: number;
  readonly detalhe: string | undefined;
  readonly erros: Record<string, string[]>;
  readonly esperaEmSegundos: number;

  constructor(resposta: Response, corpo: z.infer<typeof problema>) {
    super(corpo.title ?? `A API respondeu ${resposta.status}`);
    this.name = 'ErroDaApi';
    this.status = resposta.status;
    this.detalhe = corpo.detail;
    this.erros = corpo.errors ?? {};
    this.esperaEmSegundos = Number(resposta.headers.get('Retry-After')) || ESPERA_SEM_CABECALHO;
  }
}

export function temStatus(erro: unknown, status: number): erro is ErroDaApi {
  return erro instanceof ErroDaApi && erro.status === status;
}

async function lerProblema(resposta: Response) {
  const corpo: unknown = await resposta.json().catch(() => null);
  return problema.safeParse(corpo).data ?? {};
}

const pagina = { abandonada: false };

export function abandonarPagina(destino: string) {
  pagina.abandonada = true;
  window.addEventListener('pageshow', ({ persisted }) => {
    if (persisted) {
      window.location.reload();
    }
  });
  window.location.replace(destino);
}

const nuncaResponder = () => new Promise<never>(() => undefined);

type Metodo = 'GET' | 'POST' | 'PUT' | 'DELETE';

async function enviar(metodo: Metodo, rota: string, corpo?: object, signal?: AbortSignal) {
  if (pagina.abandonada) {
    return nuncaResponder();
  }
  const resposta = await fetch(`/api/v1${rota}`, {
    method: metodo,
    credentials: 'include',
    signal: signal ?? null,
    ...(corpo && { headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(corpo) }),
  });
  if (!resposta.ok) {
    throw new ErroDaApi(resposta, await lerProblema(resposta));
  }
  return resposta;
}

export async function buscar<T>(rota: string, signal?: AbortSignal) {
  const resposta = await enviar('GET', rota, undefined, signal);
  return (await resposta.json()) as T;
}

export async function alterar(metodo: Exclude<Metodo, 'GET'>, rota: string, corpo?: object) {
  await enviar(metodo, rota, corpo);
}

export async function criar(rota: string, corpo: object) {
  const resposta = await enviar('POST', rota, corpo);
  return z.string().parse(await resposta.json());
}
