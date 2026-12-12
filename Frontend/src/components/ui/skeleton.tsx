import { cn } from 'cn';
import type * as React from 'react';

function Skeleton({ className, ...props }: React.ComponentProps<'span'>) {
  return <span data-slot="skeleton" className={cn('block animate-pulse rounded-sm bg-muted', className)} {...props} />;
}

export { Skeleton };
