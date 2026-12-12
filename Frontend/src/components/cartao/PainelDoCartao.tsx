import { X } from 'lucide-react';
import { Dialog as DialogPrimitive } from 'radix-ui';
import type { Cartao } from '@/api/quadro';
import { Kbd } from '@/components/Kbd';
import { Button } from '@/components/ui/button';
import { Sheet, SheetContent } from '@/components/ui/sheet';
import { rotuloDaColuna } from '@/lib/colunas';
import { focarCartao } from '@/components/quadro/idsDosCampos';
import { CorpoDoCartao } from './CorpoDoCartao';

export interface PainelProps {
  cartao: Cartao;
  aberto: boolean;
  aoFechar: () => void;
}

const listaDeTagsAberta = (alvo: EventTarget | null) =>
  alvo instanceof Element && alvo.closest('[data-lista-aberta="true"]') !== null;

export function PainelDoCartao({ cartao, aberto, aoFechar }: PainelProps) {
  return (
    <Sheet open={aberto} onOpenChange={aoFechar}>
      <SheetContent
        tabIndex={-1}
        aria-describedby={undefined}
        onOpenAutoFocus={(evento) => {
          evento.preventDefault();
          (evento.currentTarget as HTMLElement).focus();
        }}
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          focarCartao(cartao.id);
        }}
        onEscapeKeyDown={(evento) => {
          if (listaDeTagsAberta(evento.target)) {
            evento.preventDefault();
          }
        }}
      >
        <CorpoDoCartao cartao={cartao} aoExcluir={aoFechar}>
          {({ corpo, situacao, exclusao }) => (
            <>
              <div className="flex h-[57px] shrink-0 items-center gap-2.5 border-b border-border pr-4 pl-7">
                <DialogPrimitive.Title className="font-mono text-xs font-normal text-muted-foreground">
                  Cartão · {rotuloDaColuna(cartao.coluna)}
                </DialogPrimitive.Title>
                <div className="ml-auto">{situacao(true)}</div>
                <DialogPrimitive.Close asChild>
                  <Button variant="ghost" size="icon" aria-label="Fechar painel">
                    <X size={16} strokeWidth={1.5} aria-hidden />
                  </Button>
                </DialogPrimitive.Close>
              </div>
              <div className="flex min-h-0 flex-1 flex-col gap-6 overflow-y-auto px-7 py-6">{corpo}</div>
              <div className="flex shrink-0 items-center gap-2.5 border-t border-border py-3.5 pr-5 pl-[18px]">
                {exclusao}
                <span className="ml-auto flex items-center gap-1.5 text-xs text-muted-foreground">
                  <Kbd>Esc</Kbd> fecha
                </span>
              </div>
            </>
          )}
        </CorpoDoCartao>
      </SheetContent>
    </Sheet>
  );
}
