import { useMutation } from '@tanstack/react-query';
import { LogOut } from 'lucide-react';
import { temStatus } from '@/api/cliente';
import { sair } from '@/api/contas';
import { fecharSessao } from '@/api/sessao';
import {
  AlertDialog,
  AlertDialogActions,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog';
import { avisarErro } from '@/lib/avisos';
import { mensagemDaFalha } from '@/lib/falhas';

interface SairDaContaProps {
  aberto: boolean;
  aoMudar: (aberto: boolean) => void;
  aoDevolverFoco: () => void;
}

export function SairDaConta({ aberto, aoMudar, aoDevolverFoco }: SairDaContaProps) {
  const saida = useMutation({
    mutationFn: sair,
    networkMode: 'always',
    onSuccess: fecharSessao,
    onError: (erro) => {
      if (!temStatus(erro, 401)) {
        avisarErro(mensagemDaFalha(erro));
      }
    },
  });

  const saindo = saida.isPending || saida.isSuccess;

  return (
    <AlertDialog
      open={aberto}
      onOpenChange={(abrir) => {
        if (!saindo) {
          aoMudar(abrir);
        }
      }}
    >
      <AlertDialogContent
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          aoDevolverFoco();
        }}
      >
        <AlertDialogTitle>Sair da conta?</AlertDialogTitle>
        <AlertDialogDescription>Você vai precisar entrar de novo para ver o seu quadro.</AlertDialogDescription>
        <AlertDialogActions
          acao={
            <>
              <LogOut size={15} strokeWidth={1.5} aria-hidden />
              Sair
            </>
          }
          pendente={saindo}
          onConfirm={(evento) => {
            evento.preventDefault();
            saida.mutate();
          }}
        />
      </AlertDialogContent>
    </AlertDialog>
  );
}
