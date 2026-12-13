import { cn } from 'cn';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import type { Progresso } from './progresso';

const COR_DO_TRECHO: Record<Coluna, string> = {
  QueroAprender: 'bg-progresso-aprender',
  Estudando: 'bg-progresso-estudando',
  Dominei: 'bg-foreground',
};

export const BordaSemProgresso = () => <div className="h-0.5 shrink-0 border-t border-border" />;

export function LinhaDeProgresso({ quantidades, dominados, total, porcentagem }: Progresso) {
  if (total === 0) {
    return <BordaSemProgresso />;
  }
  return (
    <div
      role="progressbar"
      aria-label="Progresso do quadro"
      aria-valuemin={0}
      aria-valuemax={100}
      aria-valuenow={porcentagem}
      aria-valuetext={`${dominados} de ${total} dominados`}
      className="flex h-0.5 shrink-0 overflow-hidden"
    >
      {COLUNAS.map(({ id }) => (
        <span
          key={id}
          data-trecho={id}
          className={cn('shrink-0 transition-[width] duration-painel ease-padrao', COR_DO_TRECHO[id])}
          style={{ width: `${(quantidades[id] / total) * 100}%` }}
        />
      ))}
    </div>
  );
}
