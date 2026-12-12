import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router';
import { cadastrar } from '@/api/contas';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { cadastroSchema } from '@/lib/validacao';
import { Campo, CampoDeSenha } from './Campo';
import {
  AlertaDeErro,
  BotaoDeEnvio,
  CabecalhoDoAcesso,
  FormularioDeAcesso,
  LinhaDeApoio,
  LinkSublinhado,
} from './PartesDoAcesso';

export function FormularioDeCadastro() {
  const navegar = useNavigate();
  const [falha, setFalha] = useState<string>();
  const { register, handleSubmit, setError, formState } = useForm({
    resolver: zodResolver(cadastroSchema),
    defaultValues: { nome: '', email: '', senha: '' },
  });
  const { errors, isSubmitting } = formState;

  const enviar = handleSubmit(async (cadastro) => {
    setFalha(undefined);
    try {
      await cadastrar(cadastro);
      await navegar('/confirme-seu-email', { state: { email: cadastro.email } });
    } catch (erro) {
      if (!mostrarErrosNosCampos(erro, ['nome', 'email', 'senha'], setError)) {
        setFalha(mensagemDaFalha(erro));
      }
    }
  });

  return (
    <FormularioDeAcesso onSubmit={(evento) => void enviar(evento)}>
      <CabecalhoDoAcesso titulo="Criar conta">Entre no dojo e monte o seu quadro de treino.</CabecalhoDoAcesso>
      {falha && <AlertaDeErro>{falha}</AlertaDeErro>}
      <Campo
        rotulo="Nome"
        autoComplete="name"
        placeholder="Como o grupo te chama?"
        erro={errors.nome?.message}
        {...register('nome')}
      />
      <Campo
        rotulo="E-mail"
        type="email"
        autoComplete="email"
        placeholder="voce@email.com"
        erro={errors.email?.message}
        {...register('email')}
      />
      <CampoDeSenha
        rotulo="Senha"
        autoComplete="new-password"
        dica="mín. 8 caracteres"
        erro={errors.senha?.message}
        {...register('senha')}
      />
      <BotaoDeEnvio enviando={isSubmitting}>Criar conta</BotaoDeEnvio>
      <LinhaDeApoio>
        Já tem conta? <LinkSublinhado para="/entrar">Entrar</LinkSublinhado>
      </LinhaDeApoio>
    </FormularioDeAcesso>
  );
}
