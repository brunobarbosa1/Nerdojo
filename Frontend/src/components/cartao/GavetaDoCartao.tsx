import { X } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Drawer, DrawerContent, DrawerTitle } from '@/components/ui/drawer';
import { focarCartao } from '@/components/quadro/idsDosCampos';
import { CorpoDoCartao } from './CorpoDoCartao';
import type { PainelProps } from './PainelDoCartao';

export function GavetaDoCartao({ cartao, aberto, aoFechar }: PainelProps) {
  return (
    <Drawer open={aberto} onOpenChange={aoFechar}>
      <DrawerContent
        tabIndex={-1}
        aria-describedby={undefined}
        className="h-[85.3dvh]"
        onOpenAutoFocus={(evento) => {
          evento.preventDefault();
          (evento.currentTarget as HTMLElement).focus();
        }}
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          focarCartao(cartao.id);
        }}
      >
        <CorpoDoCartao cartao={cartao} naGaveta aoExcluir={aoFechar}>
          {({ corpo, situacao, exclusao }) => (
            <>
              <div className="flex h-12 shrink-0 items-center justify-between pr-2 pl-5">
                <DrawerTitle className="font-mono text-xs font-normal text-muted-foreground">Cartão</DrawerTitle>
                <Button
                  variant="ghost"
                  className="size-11 rounded-[10px]"
                  aria-label="Fechar painel"
                  onClick={aoFechar}
                >
                  <X size={18} strokeWidth={1.5} aria-hidden />
                </Button>
              </div>
              <div className="flex min-h-0 flex-1 flex-col gap-5 overflow-y-auto px-5 pt-1 pb-4">{corpo}</div>
              <div className="flex shrink-0 items-center border-t border-border px-3 pt-2.5 pb-[max(24px,env(safe-area-inset-bottom))]">
                {exclusao}
                <div className="ml-auto pr-2">{situacao(false)}</div>
              </div>
            </>
          )}
        </CorpoDoCartao>
      </DrawerContent>
    </Drawer>
  );
}
