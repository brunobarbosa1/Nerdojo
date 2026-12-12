import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { emailSchema } from '@/lib/validacao';
import { Campo } from './Campo';
import { AlertaDeErro, BotaoDeEnvio, CabecalhoDoAcesso, FormularioDeAcesso } from './PartesDoAcesso';

interface FormularioDeEmailProps {
  titulo: React.ReactNode;
  subtitulo?: string;
  rotuloDoEnvio: string;
  aoEnviar: (email: string) => Promise<void>;
  children: React.ReactNode;
}

export function FormularioDeEmail({ titulo, subtitulo, rotuloDoEnvio, aoEnviar, children }: FormularioDeEmailProps) {
  const [falha, setFalha] = useState<string>();
  const { register, handleSubmit, setError, formState } = useForm({
    resolver: zodResolver(emailSchema),
    defaultValues: { email: '' },
  });

  const enviar = handleSubmit(async ({ email }) => {
    setFalha(undefined);
    try {
      await aoEnviar(email);
    } catch (erro) {
      if (!mostrarErrosNosCampos(erro, ['email'], setError)) {
        setFalha(mensagemDaFalha(erro));
      }
    }
  });

  return (
    <FormularioDeAcesso onSubmit={(evento) => void enviar(evento)}>
      <CabecalhoDoAcesso titulo={titulo}>{subtitulo}</CabecalhoDoAcesso>
      {falha && <AlertaDeErro>{falha}</AlertaDeErro>}
      <Campo
        rotulo="E-mail"
        type="email"
        autoComplete="email"
        placeholder="voce@email.com"
        erro={formState.errors.email?.message}
        {...register('email')}
      />
      <BotaoDeEnvio enviando={formState.isSubmitting}>{rotuloDoEnvio}</BotaoDeEnvio>
      {children}
    </FormularioDeAcesso>
  );
}
