import { cn } from 'cn';
import { Dialog as DialogPrimitive } from 'radix-ui';
import type * as React from 'react';
import { DialogOverlay } from '@/components/ui/dialog';

const Sheet = DialogPrimitive.Root;

function SheetContent({ className, ...props }: React.ComponentProps<typeof DialogPrimitive.Content>) {
  return (
    <DialogPrimitive.Portal>
      <DialogOverlay className="[--duracao:var(--duracao-padrao)]" />
      <DialogPrimitive.Content
        data-slot="sheet-content"
        className={cn(
          'fixed inset-y-0 right-0 z-50 flex w-[520px] max-w-full flex-col border-l border-border bg-card text-card-foreground shadow-sheet presenca translate-x-0 transition-[translate] outline-none [--duracao:var(--duracao-padrao)] data-closed:translate-x-full starting:translate-x-full',
          className,
        )}
        {...props}
      />
    </DialogPrimitive.Portal>
  );
}

export { Sheet, SheetContent };
