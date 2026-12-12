import { cn } from 'cn';
import { Check } from 'lucide-react';

export function CaixaMarcada({ marcada }: { marcada: boolean }) {
  return (
    <span
      aria-hidden
      className={cn(
        'flex size-4 shrink-0 items-center justify-center rounded-sm border text-background',
        marcada ? 'border-foreground bg-foreground' : 'border-border-strong',
      )}
    >
      {marcada && <Check size={11} strokeWidth={3} />}
    </span>
  );
}
