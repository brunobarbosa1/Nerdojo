import { cn } from 'cn';
import { Check } from 'lucide-react';

export function CheckDeDominado({ mini = false }: { mini?: boolean }) {
  return (
    <span
      aria-hidden
      data-slot="check-de-dominado"
      className={cn(
        'flex shrink-0 items-center justify-center rounded-full bg-foreground text-background',
        mini ? 'size-[13px]' : 'size-4',
      )}
    >
      <Check size={mini ? 8 : 10} strokeWidth={mini ? 3.5 : 3} />
    </span>
  );
}
