import type { FieldPath, FieldValues, UseFormSetError } from 'react-hook-form';
import { ErroDaApi, temStatus } from '@/api/cliente';
import { emMinutos } from './espera';

export const SERVIDOR_OCUPADO = 'Servidor ocupado. Tente de novo em instantes.';
export const SEM_RESPOSTA = 'Não foi possível falar com o servidor. Tente de novo.';

export function mensagemDaFalha(erro: unknown) {
  if (temStatus(erro, 429)) {
    return `Muitas tentativas. Tente de novo em ${emMinutos(erro.esperaEmSegundos)}.`;
  }
  if (temStatus(erro, 503)) {
    return SERVIDOR_OCUPADO;
  }
  return (erro instanceof ErroDaApi && erro.detalhe) || SEM_RESPOSTA;
}

export function mostrarErrosNosCampos<T extends FieldValues>(
  erro: unknown,
  campos: FieldPath<T>[],
  setError: UseFormSetError<T>,
) {
  if (!temStatus(erro, 400)) {
    return false;
  }
  const comErro = campos.filter((campo) => erro.erros[campo]?.[0]);
  comErro.forEach((campo, indice) => {
    setError(campo, { message: erro.erros[campo]?.[0] }, { shouldFocus: indice === 0 });
  });
  return comErro.length > 0;
}
