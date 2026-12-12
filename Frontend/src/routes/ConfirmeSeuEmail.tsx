import { MailCheck } from 'lucide-react';
import { useLocation } from 'react-router';
import { z } from 'zod';
import { reenviarConfirmacao } from '@/api/contas';
import { AvisoDeEmailEnviado } from '@/components/conta/AvisoDeEmailEnviado';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import {
  BotaoDeLink,
  CabecalhoDoAcesso,
  TituloConfirmeSeuEmail,
  LinhaDeApoio,
  LinkSublinhado,
} from '@/components/conta/PartesDoAcesso';

const vindoDoCadastro = z.object({ email: z.string() });

export function ConfirmeSeuEmail() {
  const navegacao = useLocation();
  const email = vindoDoCadastro.safeParse(navegacao.state).data?.email;
  const voltar = (
    <LinhaDeApoio>
      <LinkSublinhado para="/entrar">Voltar para Entrar</LinkSublinhado>
    </LinhaDeApoio>
  );

  return (
    <LayoutDeAcesso titulo="Confirme seu e-mail">
      {email ? (
        <AvisoDeEmailEnviado
          titulo={<TituloConfirmeSeuEmail />}
          texto={
            <>
              Se <strong className="font-medium break-words text-foreground">{email}</strong> puder receber, enviamos um
              link para lá. Ele vale por 24 horas.
            </>
          }
          rotuloDoReenvio="Reenviar link"
          aoReenviar={() => reenviarConfirmacao(email)}
        >
          {voltar}
        </AvisoDeEmailEnviado>
      ) : (
        <div className="flex flex-col gap-[22px]">
          <CabecalhoDoAcesso icone={MailCheck} titulo={<TituloConfirmeSeuEmail />}>
            Enviamos um link no seu e-mail. Ele vale por 24 horas.
          </CabecalhoDoAcesso>
          <BotaoDeLink para="/confirmar-email/reenviar" variant="outline">
            Reenviar link
          </BotaoDeLink>
          {voltar}
        </div>
      )}
    </LayoutDeAcesso>
  );
}
