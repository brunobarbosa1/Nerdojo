import { cn } from 'cn';
import { Popover as PopoverPrimitive } from 'radix-ui';
import type * as React from 'react';

const Popover = PopoverPrimitive.Root;
const PopoverTrigger = PopoverPrimitive.Trigger;

function PopoverContent({
  className,
  sideOffset = 8,
  ...props
}: React.ComponentProps<typeof PopoverPrimitive.Content>) {
  return (
    <PopoverPrimitive.Portal>
      <PopoverPrimitive.Content
        data-slot="popover-content"
        sideOffset={sideOffset}
        collisionPadding={16}
        className={cn(
          'z-50 overflow-hidden rounded-[10px] border border-border bg-popover text-popover-foreground shadow-floating presenca scale-100 transition-[scale,opacity] outline-none [--duracao:var(--duracao-padrao)] origin-(--radix-popover-content-transform-origin) data-closed:scale-96 data-closed:opacity-0 starting:scale-96 starting:opacity-0',
          className,
        )}
        {...props}
      />
    </PopoverPrimitive.Portal>
  );
}

export { Popover, PopoverContent, PopoverTrigger };
