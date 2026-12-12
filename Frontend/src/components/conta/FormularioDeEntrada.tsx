import { zodResolver } from '@hookform/resolvers/zod';
import { useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from 'react-router';
import { temStatus } from '@/api/cliente';
import { entrar } from '@/api/contas';
import { abrirSessao } from '@/api/sessao';
import { avisarErro } from '@/lib/avisos';
import { emSegundos } from '@/lib/espera';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { entradaSchema } from '@/lib/validacao';
import { Campo, CampoDeSenha } from './Campo';
import {
  AlertaDeErro,
  Aviso,
  BotaoDeEnvio,
  CabecalhoDoAcesso,
  FormularioDeAcesso,
  LinhaDeApoio,
  LinkSublinhado,
} from './PartesDoAcesso';

export function FormularioDeEntrada({ sessaoTerminou }: { sessaoTerminou: boolean }) {
  const cliente = useQueryClient();
  const [recusado, setRecusado] = useState(false);
  const { register, handleSubmit, setError, setFocus, formState } = useForm({
    resolver: zodResolver(entradaSchema),
    defaultValues: { email: '', senha: '' },
  });
  const { errors, isSubmitting } = formState;

  const enviar = handleSubmit(async (credenciais) => {
    setRecusado(false);
    try {
      await entrar(credenciais);
      await abrirSessao(cliente);
    } catch (erro) {
      if (temStatus(erro, 401)) {
        setRecusado(true);
        setFocus('senha', { shouldSelect: true });
      } else if (temStatus(erro, 429)) {
        avisarErro(`Muitas tentativas. Tente de novo em ${emSegundos(erro.esperaEmSegundos)}.`);
      } else if (!mostrarErrosNosCampos(erro, ['email', 'senha'], setError)) {
        avisarErro(mensagemDaFalha(erro));
      }
    }
  });

  return (
    <FormularioDeAcesso onSubmit={(evento) => void enviar(evento)}>
      <CabecalhoDoAcesso titulo="Entrar">Continue de onde você parou.</CabecalhoDoAcesso>
      {recusado ? (
        <div className="flex flex-col gap-2.5">
          <AlertaDeErro>E-mail ou senha inválidos.</AlertaDeErro>
          <p className="text-[13px] leading-normal text-muted-foreground">
            Acabou de criar a conta? Confirme o e-mail antes de entrar.{' '}
            <LinkSublinhado para="/confirmar-email/reenviar">Reenviar link</LinkSublinhado>
          </p>
        </div>
      ) : (
        sessaoTerminou && <Aviso>Sua sessão terminou. Entre de novo.</Aviso>
      )}
      <Campo
        rotulo="E-mail"
        type="email"
        autoComplete="email"
        placeholder="voce@email.com"
        erro={errors.email?.message}
        {...(recusado && { 'aria-invalid': true })}
        {...register('email')}
      />
      <CampoDeSenha
        rotulo="Senha"
        autoComplete="current-password"
        erro={errors.senha?.message}
        aoLadoDoRotulo={
          <Link
            to="/esqueci-a-senha"
            className="relative rounded-xs text-[13px] text-muted-foreground underline-offset-[3px] hover:underline max-md:after:absolute max-md:after:-inset-x-1 max-md:after:-top-[22px] max-md:after:-bottom-[6px]"
          >
            Esqueceu a senha?
          </Link>
        }
        {...(recusado && { 'aria-invalid': true })}
        {...register('senha')}
      />
      <BotaoDeEnvio enviando={isSubmitting}>Entrar</BotaoDeEnvio>
      <LinhaDeApoio>
        Ainda não tem conta? <LinkSublinhado para="/criar-conta">Criar conta</LinkSublinhado>
      </LinhaDeApoio>
    </FormularioDeAcesso>
  );
}
