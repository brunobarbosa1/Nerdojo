import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { temStatus } from '@/api/cliente';
import { confirmarEmail } from '@/api/contas';
import { CampoDeSenha } from '@/components/conta/Campo';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import {
  AlertaDeErro,
  BotaoDeEnvio,
  BotaoDeLink,
  CabecalhoDoAcesso,
  TituloConfirmeSeuEmail,
  FormularioDeAcesso,
  LinhaDeApoio,
  LinkSublinhado,
} from '@/components/conta/PartesDoAcesso';
import { LinkInvalido, LinkUsadoComSucesso } from '@/components/conta/ResultadoDoLink';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { useLinkDoEmail, type LinkDoEmail } from '@/lib/linkDoEmail';
import { senhaDaContaSchema } from '@/lib/validacao';

const LINK_OU_SENHA_RECUSADOS = 'O link é inválido ou venceu, ou a senha está incorreta.';

function FormularioDeConfirmacao({ link, aoConfirmar }: { link: LinkDoEmail; aoConfirmar: () => void }) {
  const [falha, setFalha] = useState<{ mensagem: string; recusado: boolean }>();
  const { register, handleSubmit, setError, formState } = useForm({
    resolver: zodResolver(senhaDaContaSchema),
    defaultValues: { senha: '' },
  });

  const enviar = handleSubmit(async ({ senha }) => {
    setFalha(undefined);
    try {
      await confirmarEmail({ ...link, senha });
      aoConfirmar();
    } catch (erro) {
      if (!mostrarErrosNosCampos(erro, ['senha'], setError)) {
        const recusado = temStatus(erro, 400);
        setFalha({ mensagem: recusado ? LINK_OU_SENHA_RECUSADOS : mensagemDaFalha(erro), recusado });
      }
    }
  });

  return (
    <FormularioDeAcesso onSubmit={(evento) => void enviar(evento)}>
      <CabecalhoDoAcesso titulo={<TituloConfirmeSeuEmail />}>
        Digite a senha que você criou no cadastro.
      </CabecalhoDoAcesso>
      {falha && <AlertaDeErro>{falha.mensagem}</AlertaDeErro>}
      <CampoDeSenha
        rotulo="Senha"
        autoComplete="current-password"
        erro={formState.errors.senha?.message}
        {...register('senha')}
      />
      <div className="flex flex-col gap-2">
        <BotaoDeEnvio enviando={formState.isSubmitting}>Confirmar e-mail</BotaoDeEnvio>
        {falha?.recusado && (
          <BotaoDeLink para="/confirmar-email/reenviar" variant="outline">
            Reenviar link
          </BotaoDeLink>
        )}
      </div>
      <LinhaDeApoio>
        Não lembra a senha? <LinkSublinhado para="/esqueci-a-senha">Criar uma nova</LinkSublinhado>
      </LinhaDeApoio>
    </FormularioDeAcesso>
  );
}

export function ConfirmarEmail() {
  const link = useLinkDoEmail();
  const [linkUsado, setLinkUsado] = useState<LinkDoEmail>();

  return (
    <LayoutDeAcesso titulo="Confirme seu e-mail">
      {link && link === linkUsado ? (
        <LinkUsadoComSucesso titulo="E-mail confirmado">Agora é só entrar e montar o seu quadro.</LinkUsadoComSucesso>
      ) : link ? (
        <FormularioDeConfirmacao
          key={link.token}
          link={link}
          aoConfirmar={() => {
            setLinkUsado(link);
          }}
        />
      ) : (
        <LinkInvalido rotulo="Reenviar link" para="/confirmar-email/reenviar" />
      )}
    </LayoutDeAcesso>
  );
}
