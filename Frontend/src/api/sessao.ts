import { MutationCache, QueryCache, QueryClient, useQuery } from '@tanstack/react-query';
import { ErroDaApi, temStatus } from './cliente';
import { obterContaAtual, type Conta } from './contas';

const CHAVE_DA_SESSAO = ['sessao'];
const LIMITE_DE_TENTATIVAS = 2;

export const PARAMETRO_DE_SESSAO_ENCERRADA = 'sessao-encerrada';

const outrasAbas = new BroadcastChannel('sessao');

const lerConta = (cliente: QueryClient) => cliente.getQueryData<Conta | null>(CHAVE_DA_SESSAO);

const recomecarEm = (endereco: string) => {
  window.location.replace(endereco);
};

const encerrarSessao = () => {
  recomecarEm(`/entrar?${PARAMETRO_DE_SESSAO_ENCERRADA}`);
};

async function obterSessao(cliente: QueryClient) {
  const anterior = lerConta(cliente);
  try {
    const conta = await obterContaAtual();
    if (anterior && anterior.id !== conta.id) {
      recomecarEm('/');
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
  outrasAbas.postMessage('entrou');
  await conferirSessao(cliente);
}

export function fecharSessao() {
  outrasAbas.postMessage('saiu');
  recomecarEm('/entrar');
}

export function criarCliente() {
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
      mutations: { gcTime: 0 },
    },
  });
  outrasAbas.addEventListener('message', () => void conferirSessao(cliente).catch(() => null));
  return cliente;
}
