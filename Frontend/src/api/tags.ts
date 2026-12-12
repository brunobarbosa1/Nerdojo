import type { CorDeTag } from '@/lib/coresDeTag';
import type { Alteracao } from './alteracoes';
import { alterar, criar } from './cliente';
import { comIdNaApi, novoIdProvisorio, registrarId } from './identidades';
import { cadaColuna, type Tag } from './quadro';

export interface DadosDaTag {
  nome: string;
  cor: CorDeTag;
}

export function criarTag(dados: DadosDaTag): Alteracao & { tagId: string } {
  const tag: Tag = { id: novoIdProvisorio(), ...dados, quantidadeDeCartoes: 0 };

  return {
    tagId: tag.id,
    aoFalhar: 'Não foi possível criar a tag. Tente de novo.',
    enviar: async () => {
      registrarId(tag.id, await criar('/tags', dados));
    },
    aplicar: (quadro) =>
      quadro.tags.some(({ id }) => id === tag.id) ? quadro : { ...quadro, tags: [...quadro.tags, tag] },
  };
}

export function editarTag(id: string, dados: DadosDaTag): Alteracao {
  return {
    aoFalhar: 'Não foi possível salvar a tag. Tente de novo.',
    enviar: () => comIdNaApi(id, (idReal) => alterar('PUT', `/tags/${idReal}`, dados)),
    aplicar: (quadro) => ({
      ...quadro,
      tags: quadro.tags.map((tag) => (tag.id === id ? { ...tag, ...dados } : tag)),
    }),
  };
}

export function excluirTag(id: string): Alteracao {
  return {
    aoFalhar: 'Não foi possível excluir a tag. Tente de novo.',
    enviar: () => comIdNaApi(id, (idReal) => alterar('DELETE', `/tags/${idReal}`)),
    aplicar: ({ cartoes, tags }) => ({
      cartoes: cadaColuna((coluna) =>
        cartoes[coluna].map((cartao) => ({ ...cartao, tagIds: cartao.tagIds.filter((tagId) => tagId !== id) })),
      ),
      tags: tags.filter((tag) => tag.id !== id),
    }),
  };
}
