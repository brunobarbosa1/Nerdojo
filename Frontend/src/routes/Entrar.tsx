import { useSearchParams } from 'react-router';
import { PARAMETRO_DE_SESSAO_ENCERRADA } from '@/api/sessao';
import { FormularioDeEntrada } from '@/components/conta/FormularioDeEntrada';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';

export function Entrar() {
  const [parametros] = useSearchParams();

  return (
    <LayoutDeAcesso>
      <FormularioDeEntrada sessaoTerminou={parametros.has(PARAMETRO_DE_SESSAO_ENCERRADA)} />
    </LayoutDeAcesso>
  );
}
