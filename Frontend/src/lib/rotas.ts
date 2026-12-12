export const ROTA_DO_CARTAO = '/cartoes/:cartaoId';

const PARAMETRO_DE_VOLTA = 'voltar';
const PARAMETRO_DE_SESSAO_ENCERRADA = 'sessao-encerrada';

const ENDERECO_DO_QUADRO = /^\/(?:cartoes\/[\w-]+)?(?:\?[^\\#\p{Cc}]*)?$/u;

export const enderecoDoCartao = (cartaoId: string) => ROTA_DO_CARTAO.replace(':cartaoId', cartaoId);

const doQuadro = (endereco: string) => ENDERECO_DO_QUADRO.test(endereco) && !endereco.includes('://');

interface Endereco {
  pathname: string;
  search: string;
}

export function enderecoDeEntrada({ pathname, search }: Endereco, sessaoTerminou = false) {
  const parametros = new URLSearchParams();
  if (sessaoTerminou) {
    parametros.set(PARAMETRO_DE_SESSAO_ENCERRADA, '');
  }
  const endereco = pathname + search;
  if (doQuadro(endereco) && endereco !== '/') {
    parametros.set(PARAMETRO_DE_VOLTA, endereco);
  }
  const consulta = parametros.toString();
  return consulta ? `/entrar?${consulta}` : '/entrar';
}

export function destinoDepoisDeEntrar(search: string) {
  const voltar = new URLSearchParams(search).get(PARAMETRO_DE_VOLTA);
  return voltar && doQuadro(voltar) ? voltar : '/';
}

export const avisaSessaoEncerrada = (search: string) => new URLSearchParams(search).has(PARAMETRO_DE_SESSAO_ENCERRADA);
