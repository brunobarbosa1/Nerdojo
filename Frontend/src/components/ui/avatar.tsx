import { cn } from 'cn';
import { Avatar as AvatarPrimitive } from 'radix-ui';
import type * as React from 'react';

function Avatar({ className, ...props }: React.ComponentProps<typeof AvatarPrimitive.Root>) {
  return (
    <AvatarPrimitive.Root
      data-slot="avatar"
      className={cn('inline-flex size-7 shrink-0 overflow-hidden rounded-full select-none', className)}
      {...props}
    />
  );
}

function AvatarFallback({ className, ...props }: React.ComponentProps<typeof AvatarPrimitive.Fallback>) {
  return (
    <AvatarPrimitive.Fallback
      data-slot="avatar-fallback"
      className={cn(
        'flex size-full items-center justify-center bg-foreground text-[11px] font-medium text-background',
        className,
      )}
      {...props}
    />
  );
}

export { Avatar, AvatarFallback };
