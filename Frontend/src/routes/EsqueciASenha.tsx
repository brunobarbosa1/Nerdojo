import { useState } from 'react';
import { pedirNovaSenha } from '@/api/contas';
import { AvisoDeEmailEnviado } from '@/components/conta/AvisoDeEmailEnviado';
import { FormularioDeEmail } from '@/components/conta/FormularioDeEmail';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import { LinhaDeApoio, LinkSublinhado } from '@/components/conta/PartesDoAcesso';

export function EsqueciASenha() {
  const [enviadoPara, setEnviadoPara] = useState<string>();
  const lembrou = (
    <LinhaDeApoio>
      Lembrou? <LinkSublinhado para="/entrar">Entrar</LinkSublinhado>
    </LinhaDeApoio>
  );

  return (
    <LayoutDeAcesso titulo="Esqueceu a senha?">
      {enviadoPara ? (
        <AvisoDeEmailEnviado
          titulo="Confira seu e-mail"
          texto={
            <>
              Se existir uma conta com{' '}
              <strong className="font-medium break-words text-foreground">{enviadoPara}</strong>, enviamos um link. Ele
              vale por 1 hora.
            </>
          }
          rotuloDoReenvio="Reenviar"
          aoReenviar={() => pedirNovaSenha(enviadoPara)}
        >
          {lembrou}
        </AvisoDeEmailEnviado>
      ) : (
        <FormularioDeEmail
          titulo="Esqueceu a senha?"
          subtitulo="Informe o e-mail da conta e enviamos um link para criar uma nova."
          rotuloDoEnvio="Enviar link"
          aoEnviar={async (email) => {
            await pedirNovaSenha(email);
            setEnviadoPara(email);
          }}
        >
          {lembrou}
        </FormularioDeEmail>
      )}
    </LayoutDeAcesso>
  );
}
