import { useCallback, useEffect, useRef, useState } from 'react';
import { editarCartao, type ConteudoDoCartao } from '@/api/cartoes';
import type { Cartao } from '@/api/quadro';
import { useQuadro } from '@/components/quadro/contexto';

const ESPERA_ANTES_DE_SALVAR = 600;

type Rascunho = Partial<Pick<Cartao, 'titulo' | 'descricao'>>;

const mesmoConteudo = (a: ConteudoDoCartao, b: ConteudoDoCartao) =>
  a.titulo === b.titulo && a.descricao === b.descricao && a.tagIds.join() === b.tagIds.join();

function montarConteudo(cartao: Cartao, rascunho: Rascunho, tagIds = cartao.tagIds): ConteudoDoCartao {
  const descricao = rascunho.descricao === undefined ? cartao.descricao : rascunho.descricao;
  return {
    titulo: rascunho.titulo?.trim() || cartao.titulo,
    descricao: descricao?.trim() || null,
    tagIds,
  };
}

export function useRascunhoDoCartao(cartao: Cartao) {
  const { alterar } = useQuadro();
  const [rascunho, setRascunho] = useState<Rascunho>({});
  const atual = useRef({ cartao, rascunho });
  const descartado = useRef(false);

  useEffect(() => {
    atual.current = { cartao, rascunho };
  }, [cartao, rascunho]);

  const salvar = useCallback(
    (tagIds?: string[]) => {
      const { cartao, rascunho } = atual.current;
      const conteudo = montarConteudo(cartao, rascunho, tagIds);
      if (descartado.current || mesmoConteudo(conteudo, cartao)) {
        return;
      }
      alterar({
        ...editarCartao(cartao.id, conteudo),
        aoRecusar: () => {
          setRascunho((maisRecente) => (maisRecente === rascunho ? {} : maisRecente));
        },
      });
    },
    [alterar],
  );

  useEffect(() => {
    const espera = setTimeout(salvar, ESPERA_ANTES_DE_SALVAR);
    return () => {
      clearTimeout(espera);
    };
  }, [rascunho, salvar]);

  useEffect(
    () => () => {
      salvar();
    },
    [salvar],
  );

  return {
    titulo: rascunho.titulo ?? cartao.titulo,
    descricao: (rascunho.descricao === undefined ? cartao.descricao : rascunho.descricao) ?? '',
    porSalvar: !mesmoConteudo(montarConteudo(cartao, rascunho), cartao),
    mudar: (mudanca: Rascunho) => {
      setRascunho((anterior) => ({ ...anterior, ...mudanca }));
    },
    concluir: () => {
      salvar();
      setRascunho({});
    },
    mudarTags: salvar,
    descartar: () => {
      descartado.current = true;
    },
  };
}
