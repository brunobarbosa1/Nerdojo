import { cn } from 'cn';
import type * as React from 'react';
import { Drawer as DrawerPrimitive } from 'vaul';

const Drawer = DrawerPrimitive.Root;
const DrawerTrigger = DrawerPrimitive.Trigger;
const DrawerTitle = DrawerPrimitive.Title;

const focarNaGaveta = (evento: Event) => {
  evento.preventDefault();
  (evento.currentTarget as HTMLElement).focus();
};

export function voltarGavetaAoLugar(gaveta: HTMLElement | null) {
  const fundo = gaveta?.ownerDocument.querySelector<HTMLElement>('[data-slot="drawer-overlay"]');
  if (gaveta) {
    gaveta.style.transform = 'translate3d(0, 0, 0)';
  }
  if (fundo) {
    fundo.style.opacity = '1';
  }
}

interface DrawerContentProps extends React.ComponentProps<typeof DrawerPrimitive.Content> {
  frequente?: boolean;
}

function DrawerContent({ className, children, frequente = false, ...props }: DrawerContentProps) {
  const ritmo = frequente && '[--duracao:var(--duracao-padrao)]';

  return (
    <DrawerPrimitive.Portal>
      <DrawerPrimitive.Overlay data-slot="drawer-overlay" className={cn('fixed inset-0 z-50 bg-scrim', ritmo)} />
      <DrawerPrimitive.Content
        data-slot="drawer-content"
        tabIndex={-1}
        aria-describedby={undefined}
        onOpenAutoFocus={focarNaGaveta}
        className={cn(
          'fixed inset-x-0 bottom-0 z-50 flex max-h-[85.3dvh] flex-col rounded-t-[18px] border-t border-border bg-card text-card-foreground shadow-drawer outline-none',
          ritmo,
          className,
        )}
        {...props}
      >
        <div aria-hidden className="mt-2 h-1 w-10 shrink-0 self-center rounded-xs bg-border-strong" />
        {children}
      </DrawerPrimitive.Content>
    </DrawerPrimitive.Portal>
  );
}

export { Drawer, DrawerContent, DrawerTitle, DrawerTrigger };
