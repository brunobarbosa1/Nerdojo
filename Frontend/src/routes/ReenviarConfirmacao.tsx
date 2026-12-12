import { useState } from 'react';
import { reenviarConfirmacao } from '@/api/contas';
import { AvisoDeEmailEnviado } from '@/components/conta/AvisoDeEmailEnviado';
import { FormularioDeEmail } from '@/components/conta/FormularioDeEmail';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import { TituloConfirmeSeuEmail, LinhaDeApoio, LinkSublinhado } from '@/components/conta/PartesDoAcesso';

export function ReenviarConfirmacao() {
  const [enviadoPara, setEnviadoPara] = useState<string>();
  const voltar = (
    <LinhaDeApoio>
      <LinkSublinhado para="/entrar">Voltar para Entrar</LinkSublinhado>
    </LinhaDeApoio>
  );

  return (
    <LayoutDeAcesso titulo="Reenviar link">
      {enviadoPara ? (
        <AvisoDeEmailEnviado
          titulo={<TituloConfirmeSeuEmail />}
          texto="Se existir uma conta com esse e-mail aguardando confirmação, enviamos um novo link."
          rotuloDoReenvio="Reenviar link"
          aoReenviar={() => reenviarConfirmacao(enviadoPara)}
        >
          {voltar}
        </AvisoDeEmailEnviado>
      ) : (
        <FormularioDeEmail
          titulo={<TituloConfirmeSeuEmail />}
          rotuloDoEnvio="Reenviar link"
          aoEnviar={async (email) => {
            await reenviarConfirmacao(email);
            setEnviadoPara(email);
          }}
        >
          {voltar}
        </FormularioDeEmail>
      )}
    </LayoutDeAcesso>
  );
}
