import type { Tag } from '@/api/quadro';
import { TagChip } from '@/components/TagChip';
import {
  AlertDialog,
  AlertDialogActions,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog';
import { contarCartoes } from '@/lib/texto';

interface ExcluirTagProps {
  tag: Tag;
  aberto: boolean;
  aoMudar: (aberto: boolean) => void;
  aoExcluir: () => void;
  aoDevolverFoco: () => void;
}

export function ExcluirTag({ tag, aberto, aoMudar, aoExcluir, aoDevolverFoco }: ExcluirTagProps) {
  const chip = (
    <TagChip nome={tag.nome} cor={tag.cor} className="gap-[5px] px-[7px] align-[1px] text-[12.5px] leading-[normal]" />
  );

  return (
    <AlertDialog open={aberto} onOpenChange={aoMudar}>
      <AlertDialogContent
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          aoDevolverFoco();
        }}
      >
        <AlertDialogTitle>Excluir tag?</AlertDialogTitle>
        <AlertDialogDescription>
          {tag.quantidadeDeCartoes === 0 ? (
            <>A tag {chip} não está em nenhum cartão.</>
          ) : (
            <>
              A tag {chip} será removida de{' '}
              <strong className="font-medium text-foreground">{contarCartoes(tag.quantidadeDeCartoes)}</strong>. Os
              cartões continuam no quadro.
            </>
          )}
        </AlertDialogDescription>
        <AlertDialogActions acao="Excluir tag" onConfirm={aoExcluir} />
      </AlertDialogContent>
    </AlertDialog>
  );
}
