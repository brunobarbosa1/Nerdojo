import type { Coluna } from '@/lib/colunas';
import type { Alteracao } from './alteracoes';
import { alterar, criar } from './cliente';
import { comIdNaApi, idNaApi, novoIdProvisorio, registrarId } from './identidades';
import { cadaColuna, type Cartao, type CartoesPorColuna, type Quadro } from './quadro';

export interface ConteudoDoCartao {
  titulo: string;
  descricao: string | null;
  tagIds: string[];
}

export interface Destino {
  coluna: Coluna;
  depoisDe: string | null;
  antesDe: string | null;
}

export const acharCartao = (cartoes: CartoesPorColuna, id: string) =>
  Object.values(cartoes)
    .flat()
    .find((cartao) => cartao.id === id);

const mudarCartoes = (quadro: Quadro, mudar: (cartoes: Cartao[], coluna: Coluna) => Cartao[]): Quadro => ({
  ...quadro,
  cartoes: cadaColuna((coluna) => mudar(quadro.cartoes[coluna], coluna)),
});

const tagsNaApi = (tagIds: string[]) => tagIds.map(idNaApi).filter((id) => id !== null);

interface NovoCartao extends Partial<ConteudoDoCartao> {
  titulo: string;
  coluna: Coluna;
}

export function criarCartao({
  titulo,
  coluna,
  descricao = null,
  tagIds = [],
}: NovoCartao): Alteracao & { cartaoId: string } {
  const agora = new Date().toISOString();
  const cartao: Cartao = {
    id: novoIdProvisorio(),
    titulo,
    descricao,
    coluna,
    posicao: '',
    tagIds,
    criadoEm: agora,
    movidoEm: agora,
  };

  return {
    cartaoId: cartao.id,
    aoFalhar: 'Não foi possível salvar o cartão. Tente de novo.',
    enviar: async () => {
      registrarId(cartao.id, await criar('/cartoes', { titulo, descricao, coluna, tagIds: tagsNaApi(tagIds) }));
    },
    aplicar: (quadro) =>
      acharCartao(quadro.cartoes, cartao.id)
        ? quadro
        : mudarCartoes(quadro, (cartoes, daColuna) => (daColuna === coluna ? [...cartoes, cartao] : cartoes)),
  };
}

export function editarCartao(id: string, conteudo: ConteudoDoCartao): Alteracao {
  return {
    aoFalhar: 'Não foi possível salvar o cartão. Tente de novo.',
    enviar: () =>
      comIdNaApi(id, (idReal) =>
        alterar('PUT', `/cartoes/${idReal}`, { ...conteudo, tagIds: tagsNaApi(conteudo.tagIds) }),
      ),
    aplicar: (quadro) =>
      mudarCartoes(quadro, (cartoes) =>
        cartoes.map((cartao) => (cartao.id === id ? { ...cartao, ...conteudo } : cartao)),
      ),
  };
}

function inserir(cartoes: Cartao[], cartao: Cartao, { depoisDe, antesDe }: Destino) {
  const acima = cartoes.findIndex(({ id }) => id === depoisDe);
  const abaixo = cartoes.findIndex(({ id }) => id === antesDe);
  const indice = acima >= 0 ? acima + 1 : abaixo >= 0 ? abaixo : cartoes.length;
  return cartoes.toSpliced(indice, 0, cartao);
}

export function moverCartao(id: string, destino: Destino): Alteracao {
  const agora = new Date().toISOString();

  return {
    aoFalhar: 'Não foi possível mover o cartão. Tente de novo.',
    enviar: () =>
      comIdNaApi(id, (idReal) =>
        alterar('POST', `/cartoes/${idReal}/mover`, {
          coluna: destino.coluna,
          depoisDeCartaoId: destino.depoisDe && idNaApi(destino.depoisDe),
          antesDeCartaoId: destino.antesDe && idNaApi(destino.antesDe),
        }),
      ),
    aplicar: (quadro) => {
      const cartao = acharCartao(quadro.cartoes, id);
      if (!cartao) {
        return quadro;
      }
      const movido: Cartao = {
        ...cartao,
        coluna: destino.coluna,
        movidoEm: cartao.coluna === destino.coluna ? cartao.movidoEm : agora,
      };
      return mudarCartoes(quadro, (cartoes, coluna) => {
        const outros = cartoes.filter((outro) => outro.id !== id);
        return coluna === destino.coluna ? inserir(outros, movido, destino) : outros;
      });
    },
  };
}

export function excluirCartao(id: string): Alteracao {
  return {
    aoFalhar: 'Não foi possível excluir o cartão. Tente de novo.',
    enviar: () => comIdNaApi(id, (idReal) => alterar('DELETE', `/cartoes/${idReal}`)),
    aplicar: (quadro) => mudarCartoes(quadro, (cartoes) => cartoes.filter((cartao) => cartao.id !== id)),
  };
}
