import { cn } from 'cn';
import type * as React from 'react';
import { Drawer as DrawerPrimitive } from 'vaul';

const Drawer = DrawerPrimitive.Root;
const DrawerTitle = DrawerPrimitive.Title;

function DrawerContent({ className, children, ...props }: React.ComponentProps<typeof DrawerPrimitive.Content>) {
  return (
    <DrawerPrimitive.Portal>
      <DrawerPrimitive.Overlay data-slot="drawer-overlay" className="fixed inset-0 z-50 bg-scrim" />
      <DrawerPrimitive.Content
        data-slot="drawer-content"
        className={cn(
          'fixed inset-x-0 bottom-0 z-50 flex flex-col rounded-t-[18px] border-t border-border bg-card text-card-foreground shadow-drawer outline-none',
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

export { Drawer, DrawerContent, DrawerTitle };
