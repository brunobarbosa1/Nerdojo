import { zodResolver } from '@hookform/resolvers/zod';
import { useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { temStatus } from '@/api/cliente';
import { redefinirSenha } from '@/api/contas';
import { conferirSessao } from '@/api/sessao';
import { CampoDeSenha } from '@/components/conta/Campo';
import { LayoutDeAcesso } from '@/components/conta/LayoutDeAcesso';
import { AlertaDeErro, BotaoDeEnvio, CabecalhoDoAcesso, FormularioDeAcesso } from '@/components/conta/PartesDoAcesso';
import { LinkInvalido, LinkUsadoComSucesso } from '@/components/conta/ResultadoDoLink';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { useLinkDoEmail, type LinkDoEmail } from '@/lib/linkDoEmail';
import { redefinicaoSchema } from '@/lib/validacao';

interface FormularioDeNovaSenhaProps {
  link: LinkDoEmail;
  aoRedefinir: () => void;
  aoRecusarLink: () => void;
}

function FormularioDeNovaSenha({ link, aoRedefinir, aoRecusarLink }: FormularioDeNovaSenhaProps) {
  const [falha, setFalha] = useState<string>();
  const { register, handleSubmit, setError, formState } = useForm({
    resolver: zodResolver(redefinicaoSchema),
    defaultValues: { novaSenha: '', confirmacao: '' },
  });
  const { errors, isSubmitting } = formState;

  const enviar = handleSubmit(async ({ novaSenha }) => {
    setFalha(undefined);
    try {
      await redefinirSenha({ ...link, novaSenha });
      aoRedefinir();
    } catch (erro) {
      if (mostrarErrosNosCampos(erro, ['novaSenha'], setError)) {
        return;
      }
      if (temStatus(erro, 400)) {
        aoRecusarLink();
      } else {
        setFalha(mensagemDaFalha(erro));
      }
    }
  });

  return (
    <FormularioDeAcesso onSubmit={(evento) => void enviar(evento)}>
      <CabecalhoDoAcesso titulo="Nova senha" />
      {falha && <AlertaDeErro>{falha}</AlertaDeErro>}
      <CampoDeSenha
        rotulo="Nova senha"
        autoComplete="new-password"
        dica="mín. 8 caracteres"
        erro={errors.novaSenha?.message}
        {...register('novaSenha')}
      />
      <CampoDeSenha
        rotulo="Confirmar nova senha"
        autoComplete="new-password"
        erro={errors.confirmacao?.message}
        {...register('confirmacao')}
      />
      <BotaoDeEnvio enviando={isSubmitting}>Salvar nova senha</BotaoDeEnvio>
    </FormularioDeAcesso>
  );
}

export function RedefinirSenha() {
  const cliente = useQueryClient();
  const link = useLinkDoEmail();
  const [linkUsado, setLinkUsado] = useState<LinkDoEmail>();
  const [linkRecusado, setLinkRecusado] = useState<LinkDoEmail>();

  return (
    <LayoutDeAcesso titulo="Nova senha">
      {link && link === linkUsado ? (
        <LinkUsadoComSucesso titulo="Senha alterada">
          Por segurança, você saiu de todos os aparelhos.
        </LinkUsadoComSucesso>
      ) : link && link !== linkRecusado ? (
        <FormularioDeNovaSenha
          key={link.token}
          link={link}
          aoRedefinir={() => {
            setLinkUsado(link);
            void conferirSessao(cliente).catch(() => null);
          }}
          aoRecusarLink={() => {
            setLinkRecusado(link);
          }}
        />
      ) : (
        <LinkInvalido rotulo="Pedir novo link" para="/esqueci-a-senha" />
      )}
    </LayoutDeAcesso>
  );
}
