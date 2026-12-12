import { cn } from 'cn';
import type * as React from 'react';

function Textarea({ className, ...props }: React.ComponentProps<'textarea'>) {
  return (
    <textarea
      data-slot="textarea"
      className={cn(
        'w-full rounded-lg border border-input bg-card px-3.5 py-3 text-sm leading-[1.6] text-foreground transition-colors placeholder:text-muted-foreground focus-visible:shadow-halo',
        className,
      )}
      {...props}
    />
  );
}

export { Textarea };
