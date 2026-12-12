import { cn } from 'cn';
import type { CorDeTag } from '@/lib/coresDeTag';

interface TagChipProps {
  nome: string;
  cor: CorDeTag;
  mini?: boolean;
  children?: React.ReactNode;
}

export function PontoDaTag({ cor, className }: { cor: CorDeTag; className?: string }) {
  return (
    <span
      aria-hidden
      className={cn('size-1.5 shrink-0 rounded-full', className)}
      style={{ background: `var(--tag-${cor}-dot)` }}
    />
  );
}

export function TagChip({ nome, cor, mini = false, children }: TagChipProps) {
  return (
    <span
      className={cn(
        'inline-flex max-w-full items-center font-medium',
        mini ? 'h-[19px] gap-[5px] rounded-[5px] px-1.5 text-[11px]' : 'h-[22px] gap-1.5 rounded-md px-2 text-xs',
      )}
      style={{ background: `var(--tag-${cor}-bg)`, color: `var(--tag-${cor}-text)` }}
    >
      <PontoDaTag cor={cor} className={mini ? 'size-[5px]' : undefined} />
      <span className="truncate">{nome}</span>
      {children}
    </span>
  );
}
