import { cn } from 'cn';
import { Dialog as DialogPrimitive } from 'radix-ui';
import type * as React from 'react';
import { DialogOverlay } from '@/components/ui/dialog';

const Sheet = DialogPrimitive.Root;

function SheetContent({ className, ...props }: React.ComponentProps<typeof DialogPrimitive.Content>) {
  return (
    <DialogPrimitive.Portal>
      <DialogOverlay />
      <DialogPrimitive.Content
        data-slot="sheet-content"
        className={cn(
          'fixed inset-y-0 right-0 z-50 flex w-[520px] max-w-full flex-col border-l border-border bg-card text-card-foreground shadow-sheet duration-200 outline-none data-closed:animate-out data-closed:slide-out-to-right data-open:animate-in data-open:slide-in-from-right',
          className,
        )}
        {...props}
      />
    </DialogPrimitive.Portal>
  );
}

export { Sheet, SheetContent };
