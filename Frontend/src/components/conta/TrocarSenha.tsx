import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { temStatus } from '@/api/cliente';
import { trocarSenha } from '@/api/contas';
import { Button } from '@/components/ui/button';
import { Dialog, DialogClose, DialogCloseButton, DialogContent, DialogTitle } from '@/components/ui/dialog';
import { avisarErro, avisarSucesso } from '@/lib/avisos';
import { mensagemDaFalha, mostrarErrosNosCampos } from '@/lib/falhas';
import { trocaDeSenhaSchema } from '@/lib/validacao';
import { CampoDeSenha } from './Campo';

function FormularioDeTroca({ aoTrocar }: { aoTrocar: () => void }) {
  const { register, handleSubmit, setError, formState } = useForm({
    resolver: zodResolver(trocaDeSenhaSchema),
    defaultValues: { senhaAtual: '', novaSenha: '', confirmacao: '' },
  });
  const { errors } = formState;
  const troca = useMutation({
    mutationFn: trocarSenha,
    gcTime: 0,
    networkMode: 'always',
    onSuccess: () => {
      aoTrocar();
      avisarSucesso('Senha alterada. As outras sessões foram encerradas.');
    },
    onError: (erro) => {
      if (temStatus(erro, 401) || mostrarErrosNosCampos(erro, ['senhaAtual', 'novaSenha'], setError)) {
        return;
      }
      if (temStatus(erro, 409)) {
        setError('senhaAtual', { message: erro.detalhe }, { shouldFocus: true });
      } else if (temStatus(erro, 429)) {
        avisarErro('Muitas tentativas. Tente de novo mais tarde.');
      } else {
        avisarErro(mensagemDaFalha(erro));
      }
    },
  });

  const enviar = handleSubmit(({ senhaAtual, novaSenha }) => {
    troca.mutate({ senhaAtual, novaSenha });
  });

  return (
    <form
      method="post"
      noValidate
      className="flex flex-col gap-[18px] px-6 pb-6"
      onSubmit={(evento) => void enviar(evento)}
    >
      <CampoDeSenha
        rotulo="Senha atual"
        autoComplete="current-password"
        erro={errors.senhaAtual?.message}
        {...register('senhaAtual')}
      />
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
      <div className="mt-1.5 flex justify-end gap-2">
        <DialogClose asChild>
          <Button variant="outline" className="max-md:h-11">
            Cancelar
          </Button>
        </DialogClose>
        <Button type="submit" className="max-md:h-11" pendente={troca.isPending}>
          Trocar senha
        </Button>
      </div>
    </form>
  );
}

interface TrocarSenhaProps {
  aberto: boolean;
  aoMudar: (aberto: boolean) => void;
  aoDevolverFoco: () => void;
}

export function TrocarSenha({ aberto, aoMudar, aoDevolverFoco }: TrocarSenhaProps) {
  return (
    <Dialog open={aberto} onOpenChange={aoMudar}>
      <DialogContent
        className="sm:max-w-[440px]"
        aria-describedby={undefined}
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          aoDevolverFoco();
        }}
      >
        <div className="flex items-center justify-between py-5 pr-4 pl-6">
          <DialogTitle>Trocar senha</DialogTitle>
          <DialogCloseButton />
        </div>
        <FormularioDeTroca
          aoTrocar={() => {
            aoMudar(false);
          }}
        />
      </DialogContent>
    </Dialog>
  );
}
