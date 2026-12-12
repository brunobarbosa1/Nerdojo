import { FormularioDeCadastro } from '@/components/conta/FormularioDeCadastro';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';

export function CriarConta() {
  return (
    <LayoutDeAcesso titulo="Criar conta">
      <FormularioDeCadastro />
    </LayoutDeAcesso>
  );
}
