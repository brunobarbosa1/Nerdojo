import { cn } from 'cn';
import { Command as CommandPrimitive } from 'cmdk';
import { Search } from 'lucide-react';
import type * as React from 'react';

function Command({ className, ...props }: React.ComponentProps<typeof CommandPrimitive>) {
  return <CommandPrimitive data-slot="command" className={cn('flex flex-col outline-none', className)} {...props} />;
}

function CommandInput({ className, ...props }: React.ComponentProps<typeof CommandPrimitive.Input>) {
  return (
    <label className={cn('flex h-[43px] shrink-0 items-center gap-2 border-b border-border px-3', className)}>
      <Search size={15} strokeWidth={1.5} className="shrink-0 text-muted-foreground" aria-hidden />
      <CommandPrimitive.Input
        data-slot="command-input"
        className="min-w-0 flex-1 bg-transparent text-sm outline-none placeholder:text-muted-foreground"
        {...props}
      />
    </label>
  );
}

function CommandList({ className, ...props }: React.ComponentProps<typeof CommandPrimitive.List>) {
  return (
    <CommandPrimitive.List
      data-slot="command-list"
      onMouseDown={(evento) => {
        evento.preventDefault();
      }}
      className={cn('scroll-py-1.5 overflow-x-hidden overflow-y-auto', className)}
      {...props}
    />
  );
}

function CommandItem({ className, ...props }: React.ComponentProps<typeof CommandPrimitive.Item>) {
  return (
    <CommandPrimitive.Item
      data-slot="command-item"
      className={cn('cursor-pointer select-none data-[selected=true]:bg-muted', className)}
      {...props}
    />
  );
}

export { Command, CommandInput, CommandItem, CommandList };
