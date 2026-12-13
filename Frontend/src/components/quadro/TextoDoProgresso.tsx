import { cn } from 'cn';
import { TooltipButton } from '@/components/ui/tooltip';
import { COLUNAS } from '@/lib/colunas';
import type { Progresso } from './progresso';

interface TextoDoProgressoProps {
  progresso: Progresso;
  distanciaDoTooltip?: number;
  className?: string;
}

export function TextoDoProgresso({ progresso, distanciaDoTooltip, className }: TextoDoProgressoProps) {
  const { quantidades, dominados, total, porcentagem } = progresso;

  return (
    <TooltipButton
      distancia={distanciaDoTooltip}
      aria-label={`${dominados} de ${total} dominados, ${porcentagem}%`}
      tooltip={COLUNAS.map(({ id, rotulo }) => `${rotulo} ${quantidades[id]}`).join(' · ')}
      className={cn('shrink-0 rounded-md font-mono text-[13px] whitespace-nowrap text-muted-foreground', className)}
    >
      <span className="text-foreground">{dominados}</span>/{total} · {porcentagem}%
    </TooltipButton>
  );
}
