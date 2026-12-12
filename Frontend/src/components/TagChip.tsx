import { cn } from 'cn';
import type { CorDeTag } from '@/lib/coresDeTag';

const TAMANHOS = {
  mini: 'h-[19px] gap-[5px] rounded-[5px] px-1.5 text-[11px]',
  normal: 'h-[22px] gap-1.5 rounded-md px-2 text-xs',
  grande: 'h-6 gap-1.5 rounded-md px-[9px] text-[12.5px]',
};

interface TagChipProps {
  nome: string;
  cor: CorDeTag;
  tamanho?: keyof typeof TAMANHOS;
  className?: string;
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

export function TagChip({ nome, cor, tamanho = 'normal', className, children }: TagChipProps) {
  return (
    <span
      className={cn('inline-flex max-w-full items-center font-medium', TAMANHOS[tamanho], className)}
      style={{ background: `var(--tag-${cor}-bg)`, color: `var(--tag-${cor}-text)` }}
    >
      <PontoDaTag cor={cor} className={tamanho === 'mini' ? 'size-[5px]' : undefined} />
      <span className="truncate">{nome}</span>
      {children}
    </span>
  );
}
