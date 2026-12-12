import { useLocation } from 'react-router';
import { FormularioDeEntrada } from '@/components/conta/FormularioDeEntrada';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import { avisaSessaoEncerrada } from '@/lib/rotas';

export function Entrar() {
  const { search } = useLocation();

  return (
    <LayoutDeAcesso titulo="Entrar">
      <FormularioDeEntrada sessaoTerminou={avisaSessaoEncerrada(search)} />
    </LayoutDeAcesso>
  );
}
