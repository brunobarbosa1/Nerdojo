import { MutationCache, notifyManager, QueryCache, QueryClient, useQuery } from '@tanstack/react-query';
import { abandonarPagina, ErroDaApi, temStatus } from './cliente';
import { obterContaAtual, type Conta } from './contas';

const CHAVE_DA_SESSAO = ['sessao'];
const LIMITE_DE_TENTATIVAS = 2;

export const PARAMETRO_DE_SESSAO_ENCERRADA = 'sessao-encerrada';

const ENTROU = 'entrou';
const SAIU = 'saiu';

const outrasAbas = new BroadcastChannel('sessao');

const lerConta = (cliente: QueryClient) => cliente.getQueryData<Conta | null>(CHAVE_DA_SESSAO);

const encerrarSessao = () => {
  abandonarPagina(`/entrar?${PARAMETRO_DE_SESSAO_ENCERRADA}`);
};

async function obterSessao(cliente: QueryClient) {
  const anterior = lerConta(cliente);
  try {
    const conta = await obterContaAtual();
    if (anterior && anterior.id !== conta.id) {
      abandonarPagina('/');
      return anterior;
    }
    return conta;
  } catch (erro) {
    if (!temStatus(erro, 401)) {
      throw erro;
    }
    if (anterior) {
      encerrarSessao();
      return anterior;
    }
    return null;
  }
}

export function useSessao() {
  return useQuery({
    queryKey: CHAVE_DA_SESSAO,
    queryFn: ({ client }) => obterSessao(client),
    gcTime: Infinity,
  });
}

export const conferirSessao = (cliente: QueryClient) =>
  cliente.invalidateQueries({ queryKey: CHAVE_DA_SESSAO }, { throwOnError: true });

export async function abrirSessao(cliente: QueryClient) {
  outrasAbas.postMessage(ENTROU);
  await conferirSessao(cliente);
}

export function fecharSessao() {
  outrasAbas.postMessage(SAIU);
  abandonarPagina('/entrar');
}

export function criarCliente() {
  notifyManager.setScheduler(queueMicrotask);
  const aoFalhar = (erro: Error) => {
    if (temStatus(erro, 401) && lerConta(cliente)) {
      encerrarSessao();
    }
  };
  const cliente: QueryClient = new QueryClient({
    queryCache: new QueryCache({ onError: aoFalhar }),
    mutationCache: new MutationCache({ onError: aoFalhar }),
    defaultOptions: {
      queries: {
        retry: (tentativas, erro) => !(erro instanceof ErroDaApi) && tentativas < LIMITE_DE_TENTATIVAS,
      },
    },
  });
  outrasAbas.addEventListener('message', ({ data }: MessageEvent<string>) => {
    if (!lerConta(cliente)) {
      void conferirSessao(cliente).catch(() => null);
    } else if (data === SAIU) {
      encerrarSessao();
    } else {
      abandonarPagina('/');
    }
  });
  return cliente;
}
