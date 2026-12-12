import { onlineManager, useMutation, useMutationState, useQuery, type QueryClient } from '@tanstack/react-query';
import { useCallback, useMemo } from 'react';
import { avisarErro } from '@/lib/avisos';
import { SERVIDOR_OCUPADO } from '@/lib/falhas';
import { temStatus } from './cliente';
import { consultaDeCartoes, consultaDeTags, type Quadro } from './quadro';

export interface Alteracao {
  enviar: () => Promise<void>;
  aplicar: (quadro: Quadro) => Quadro;
  aoFalhar: string;
  aoRecusar?: () => void;
}

const CHAVE_DAS_ALTERACOES = ['alteracoes'];
const SEM_CONEXAO = 'Sem conexão. Suas mudanças serão enviadas quando a internet voltar.';

const avisarSemConexao = () => {
  avisarErro(SEM_CONEXAO);
};

onlineManager.subscribe((conectado) => {
  if (!conectado) {
    avisarSemConexao();
  }
});

function mensagemDaRecusa(erro: Error, aoFalhar: string) {
  if (temStatus(erro, 409)) {
    return erro.detalhe ?? aoFalhar;
  }
  return temStatus(erro, 503) ? SERVIDOR_OCUPADO : aoFalhar;
}

async function confirmarNoCache(cliente: QueryClient, { aplicar }: Alteracao) {
  await cliente.cancelQueries({ queryKey: ['quadro'] });
  const cartoes = cliente.getQueryData(consultaDeCartoes.queryKey);
  const tags = cliente.getQueryData(consultaDeTags.queryKey);
  if (cartoes && tags) {
    const quadro = aplicar({ cartoes, tags });
    cliente.setQueryData(consultaDeCartoes.queryKey, quadro.cartoes);
    cliente.setQueryData(consultaDeTags.queryKey, quadro.tags);
  }
}

export function useAlterar() {
  const { mutate } = useMutation({
    mutationKey: CHAVE_DAS_ALTERACOES,
    scope: { id: 'alteracoes' },
    mutationFn: (alteracao: Alteracao) => alteracao.enviar(),
    retry: (tentativas, erro) => temStatus(erro, 429) && tentativas === 0,
    retryDelay: (_, erro) => (temStatus(erro, 429) ? erro.esperaEmSegundos * 1000 : 0),
    onMutate: () => {
      if (!onlineManager.isOnline()) {
        avisarSemConexao();
      }
    },
    onSuccess: (_resposta, alteracao, _resultado, { client }) => confirmarNoCache(client, alteracao),
    onError: (erro, { aoFalhar, aoRecusar }) => {
      aoRecusar?.();
      if (!temStatus(erro, 401)) {
        avisarErro(mensagemDaRecusa(erro, aoFalhar));
      }
    },
    onSettled: (_resposta, _erro, _alteracao, _resultado, { client }) => {
      if (client.isMutating({ mutationKey: CHAVE_DAS_ALTERACOES }) === 1) {
        void client.invalidateQueries({ queryKey: ['quadro'] });
      }
    },
  });

  return useCallback(
    (alteracao: Alteracao) => {
      mutate(alteracao);
    },
    [mutate],
  );
}

function comContagemDeCartoes({ cartoes, tags }: Quadro): Quadro {
  const contagem = new Map<string, number>();
  for (const tagId of Object.values(cartoes)
    .flat()
    .flatMap((cartao) => cartao.tagIds)) {
    contagem.set(tagId, (contagem.get(tagId) ?? 0) + 1);
  }
  return { cartoes, tags: tags.map((tag) => ({ ...tag, quantidadeDeCartoes: contagem.get(tag.id) ?? 0 })) };
}

export function useQuadroAtual() {
  const cartoes = useQuery(consultaDeCartoes);
  const tags = useQuery(consultaDeTags);
  const pendentes = useMutationState({
    filters: { mutationKey: CHAVE_DAS_ALTERACOES, status: 'pending' },
    select: ({ state }) => (state.variables as Alteracao).aplicar,
  });
  const quadro = useMemo(() => {
    if (!cartoes.data || !tags.data) {
      return undefined;
    }
    const base: Quadro = { cartoes: cartoes.data, tags: tags.data };
    return comContagemDeCartoes(pendentes.reduce((atual, aplicar) => aplicar(atual), base));
  }, [cartoes.data, tags.data, pendentes]);

  return {
    quadro,
    salvando: pendentes.length > 0,
    falhou: !quadro && (cartoes.isError || tags.isError),
    tentarDeNovo: () => {
      void cartoes.refetch();
      void tags.refetch();
    },
  };
}
