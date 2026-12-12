import { cn } from 'cn';
import type * as React from 'react';

function Input({ className, ...props }: React.ComponentProps<'input'>) {
  return (
    <input
      data-slot="input"
      className={cn(
        'h-11 w-full min-w-0 rounded-lg border border-input bg-card px-3.5 text-[15px] text-foreground transition-colors placeholder:text-muted-foreground focus-visible:shadow-halo disabled:cursor-not-allowed disabled:opacity-50 aria-invalid:border-destructive',
        className,
      )}
      {...props}
    />
  );
}

export { Input };
