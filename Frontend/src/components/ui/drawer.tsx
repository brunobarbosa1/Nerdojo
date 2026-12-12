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

const VOLTA_AO_LUGAR = '0.3s cubic-bezier(0.32, 0.72, 0, 1)';

export function voltarGavetaAoLugar(gaveta: HTMLElement | null) {
  const fundo = gaveta?.ownerDocument.querySelector<HTMLElement>('[data-slot="drawer-overlay"]');
  if (gaveta) {
    Object.assign(gaveta.style, { transform: 'translate3d(0, 0, 0)', transition: `transform ${VOLTA_AO_LUGAR}` });
  }
  if (fundo) {
    Object.assign(fundo.style, { opacity: '1', transition: `opacity ${VOLTA_AO_LUGAR}` });
  }
}

function DrawerContent({ className, children, ...props }: React.ComponentProps<typeof DrawerPrimitive.Content>) {
  return (
    <DrawerPrimitive.Portal>
      <DrawerPrimitive.Overlay data-slot="drawer-overlay" className="fixed inset-0 z-50 bg-scrim" />
      <DrawerPrimitive.Content
        data-slot="drawer-content"
        tabIndex={-1}
        aria-describedby={undefined}
        onOpenAutoFocus={focarNaGaveta}
        className={cn(
          'fixed inset-x-0 bottom-0 z-50 flex max-h-[85.3dvh] flex-col rounded-t-[18px] border-t border-border bg-card text-card-foreground shadow-drawer outline-none',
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
