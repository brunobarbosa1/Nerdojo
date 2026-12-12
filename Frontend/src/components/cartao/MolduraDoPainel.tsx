import { X } from 'lucide-react';
import { Dialog as DialogPrimitive } from 'radix-ui';
import { useEffect, useRef } from 'react';
import { Button } from '@/components/ui/button';
import { Drawer, DrawerContent, DrawerTitle, voltarGavetaAoLugar } from '@/components/ui/drawer';
import { Sheet, SheetContent } from '@/components/ui/sheet';
import { useIsMobile } from '@/hooks/useIsMobile';

const listaDeTagsAberta = (alvo: EventTarget | null) =>
  alvo instanceof Element && alvo.closest('[data-lista-aberta="true"]') !== null;

interface MolduraDoPainelProps {
  aberto: boolean;
  campoInicial?: React.RefObject<HTMLElement | null>;
  confirmarAntesDeFechar?: (() => void) | undefined;
  aoFechar: () => void;
  aoDevolverFoco: () => void;
  children: React.ReactNode;
}

export function MolduraDoPainel(props: MolduraDoPainelProps) {
  const { aberto, campoInicial, confirmarAntesDeFechar, aoFechar, aoDevolverFoco, children } = props;
  const isMobile = useIsMobile();
  const painel = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (aberto && painel.current && !painel.current.contains(document.activeElement)) {
      (campoInicial?.current ?? painel.current).focus();
    }
  }, [aberto, campoInicial]);

  const aoPedirParaFechar = () => {
    if (confirmarAntesDeFechar) {
      voltarGavetaAoLugar(painel.current);
      confirmarAntesDeFechar();
    } else {
      aoFechar();
    }
  };

  const foco = {
    tabIndex: -1,
    'aria-describedby': undefined,
    onOpenAutoFocus: (evento: Event) => {
      evento.preventDefault();
      (campoInicial?.current ?? (evento.currentTarget as HTMLElement)).focus();
    },
    onCloseAutoFocus: (evento: Event) => {
      evento.preventDefault();
      aoDevolverFoco();
    },
  };

  if (isMobile) {
    return (
      <Drawer open={aberto} onOpenChange={aoPedirParaFechar}>
        <DrawerContent ref={painel} frequente className="h-[85.3dvh]" {...foco}>
          {children}
        </DrawerContent>
      </Drawer>
    );
  }
  return (
    <Sheet open={aberto} onOpenChange={aoPedirParaFechar}>
      <SheetContent
        ref={painel}
        {...foco}
        onEscapeKeyDown={(evento) => {
          if (listaDeTagsAberta(evento.target)) {
            evento.preventDefault();
          }
        }}
      >
        {children}
      </SheetContent>
    </Sheet>
  );
}

export function CabecalhoDoPainel({ titulo, children }: { titulo: React.ReactNode; children?: React.ReactNode }) {
  const isMobile = useIsMobile();
  const Titulo = isMobile ? DrawerTitle : DialogPrimitive.Title;

  return (
    <div className="flex h-12 shrink-0 items-center gap-2.5 pr-2 pl-5 md:h-[57px] md:border-b md:border-border md:pr-4 md:pl-7">
      <Titulo className="font-mono text-xs font-normal text-muted-foreground">{titulo}</Titulo>
      <div className="ml-auto">
        <div className="max-md:hidden">{children}</div>
      </div>
      <DialogPrimitive.Close asChild>
        <Button
          variant="ghost"
          className="size-11 rounded-[10px] p-0 md:size-8 md:rounded-lg"
          aria-label="Fechar painel"
        >
          <X strokeWidth={1.5} className="size-[18px] md:size-4" aria-hidden />
        </Button>
      </DialogPrimitive.Close>
    </div>
  );
}

export function MioloDoPainel({ children }: { children: React.ReactNode }) {
  return (
    <div className="flex min-h-0 flex-1 flex-col gap-5 overflow-y-auto px-5 pt-1 pb-4 md:gap-6 md:px-7 md:py-6">
      {children}
    </div>
  );
}

export function RodapeDoPainel({ children }: { children: React.ReactNode }) {
  return (
    <div className="flex shrink-0 items-center gap-2.5 border-t border-border px-3 pt-2.5 pb-[max(24px,env(safe-area-inset-bottom))] md:py-3.5 md:pr-5 md:pl-[18px]">
      {children}
    </div>
  );
}
