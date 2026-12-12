import { Trash2 } from 'lucide-react';
import {
  AlertDialog,
  AlertDialogActions,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog';
import { Button } from '@/components/ui/button';

interface ExcluirCartaoProps {
  titulo: string;
  aberto: boolean;
  aoMudar: (aberto: boolean) => void;
  aoExcluir: () => void;
}

export function ExcluirCartao({ titulo, aberto, aoMudar, aoExcluir }: ExcluirCartaoProps) {
  return (
    <>
      <Button
        variant="ghost"
        className="px-2.5 text-destructive hover:text-destructive max-md:h-11 max-md:rounded-[10px] max-md:px-3 max-md:text-sm"
        onClick={() => {
          aoMudar(true);
        }}
      >
        <Trash2 strokeWidth={1.5} className="size-4 md:size-[15px]" aria-hidden />
        Excluir cartão
      </Button>
      <AlertDialog open={aberto} onOpenChange={aoMudar}>
        <AlertDialogContent>
          <AlertDialogTitle>Excluir cartão?</AlertDialogTitle>
          <AlertDialogDescription>
            <strong className="font-medium text-foreground">{titulo}</strong> será excluído. Essa ação não pode ser
            desfeita.
          </AlertDialogDescription>
          <AlertDialogActions acao="Excluir cartão" onConfirm={aoExcluir} />
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}
