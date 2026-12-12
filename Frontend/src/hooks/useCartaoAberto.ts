import { useCallback, useEffect, useRef, useState } from 'react';
import { useLocation, useMatch, useNavigate } from 'react-router';
import { acharCartao } from '@/api/cartoes';
import { idNaApi, idNaTela } from '@/api/identidades';
import type { CartoesPorColuna } from '@/api/quadro';
import { avisarErro } from '@/lib/avisos';
import { enderecoDoCartao, ROTA_DO_CARTAO } from '@/lib/rotas';

interface EstadoDaNavegacao {
  veioDoQuadro?: boolean;
}

export function useCartaoAberto(cartoes: CartoesPorColuna) {
  const navigate = useNavigate();
  const endereco = useLocation();
  const { search } = endereco;
  const estado = endereco.state as EstadoDaNavegacao | null;
  const idNoEndereco = useMatch(ROTA_DO_CARTAO)?.params.cartaoId;
  const cartaoId = idNoEndereco && idNaTela(idNoEndereco);
  const [ultimoId, setUltimoId] = useState(cartaoId);
  const fechando = useRef(false);

  if (cartaoId && cartaoId !== ultimoId) {
    setUltimoId(cartaoId);
  }

  const cartao = ultimoId ? acharCartao(cartoes, ultimoId) : undefined;
  const aberto = cartaoId !== undefined && cartao?.id === cartaoId;
  const idDefinitivo = cartaoId && idNaApi(cartaoId);

  useEffect(() => {
    fechando.current = false;
  }, [idNoEndereco]);

  useEffect(() => {
    if (cartaoId && !aberto && !fechando.current) {
      avisarErro('Cartão não encontrado.');
      void navigate({ pathname: '/', search }, { replace: true });
    }
  }, [cartaoId, aberto, search, navigate]);

  useEffect(() => {
    if (aberto && idDefinitivo && idDefinitivo !== idNoEndereco && !fechando.current) {
      void navigate({ pathname: enderecoDoCartao(idDefinitivo), search }, { replace: true, state: estado });
    }
  }, [aberto, idDefinitivo, idNoEndereco, search, estado, navigate]);

  const abrir = useCallback(
    (id: string) => {
      const veioDoQuadro: EstadoDaNavegacao = { veioDoQuadro: true };
      const pathname = enderecoDoCartao(idNaApi(id) ?? id);
      void navigate({ pathname, search }, { state: veioDoQuadro, flushSync: true });
    },
    [navigate, search],
  );

  const fechar = () => {
    if (!cartaoId || fechando.current) {
      return;
    }
    fechando.current = true;
    if (estado?.veioDoQuadro) {
      void navigate(-1);
    } else {
      void navigate({ pathname: '/', search }, { replace: true, flushSync: true });
    }
  };

  return { cartao, aberto, abrir, fechar };
}
