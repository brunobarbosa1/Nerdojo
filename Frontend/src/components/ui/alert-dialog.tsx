import { cn } from 'cn';
import { AlertDialog as AlertDialogPrimitive } from 'radix-ui';
import type * as React from 'react';
import { Button } from '@/components/ui/button';

const AlertDialog = AlertDialogPrimitive.Root;

function AlertDialogContent({ className, ...props }: React.ComponentProps<typeof AlertDialogPrimitive.Content>) {
  return (
    <AlertDialogPrimitive.Portal>
      <AlertDialogPrimitive.Overlay
        data-slot="alert-dialog-overlay"
        className="fixed inset-0 z-50 bg-scrim-nested duration-150 data-closed:animate-out data-closed:fade-out-0 data-open:animate-in data-open:fade-in-0"
      />
      <AlertDialogPrimitive.Content
        data-slot="alert-dialog-content"
        className={cn(
          'fixed top-[30dvh] left-1/2 z-50 flex w-[calc(100%-2rem)] max-w-[420px] -translate-x-1/2 flex-col gap-2.5 rounded-xl border border-border bg-card p-6 text-card-foreground shadow-dialog duration-150 outline-none data-closed:animate-out data-closed:fade-out-0 data-open:animate-in data-open:fade-in-0',
          className,
        )}
        {...props}
      />
    </AlertDialogPrimitive.Portal>
  );
}

function AlertDialogTitle({ className, ...props }: React.ComponentProps<typeof AlertDialogPrimitive.Title>) {
  return (
    <AlertDialogPrimitive.Title
      data-slot="alert-dialog-title"
      className={cn('text-xl font-normal tracking-[-0.03em]', className)}
      {...props}
    />
  );
}

function AlertDialogDescription({
  className,
  ...props
}: React.ComponentProps<typeof AlertDialogPrimitive.Description>) {
  return (
    <AlertDialogPrimitive.Description
      data-slot="alert-dialog-description"
      className={cn('text-sm leading-[1.6] wrap-anywhere text-muted-foreground', className)}
      {...props}
    />
  );
}

interface AlertDialogActionsProps {
  acao: React.ReactNode;
  recusa?: string;
  onConfirm: () => void;
}

function AlertDialogActions({ acao, recusa = 'Cancelar', onConfirm }: AlertDialogActionsProps) {
  return (
    <div className="mt-3 flex justify-end gap-2">
      <AlertDialogPrimitive.Cancel asChild>
        <Button variant="outline" className="h-9 px-3.5 max-md:h-11">
          {recusa}
        </Button>
      </AlertDialogPrimitive.Cancel>
      <AlertDialogPrimitive.Action asChild>
        <Button variant="destructive" className="h-9 px-3.5 max-md:h-11" onClick={onConfirm}>
          {acao}
        </Button>
      </AlertDialogPrimitive.Action>
    </div>
  );
}

export { AlertDialog, AlertDialogActions, AlertDialogContent, AlertDialogDescription, AlertDialogTitle };
