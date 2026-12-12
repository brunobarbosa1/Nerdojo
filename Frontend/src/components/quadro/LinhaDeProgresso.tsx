import { Skeleton } from '@/components/ui/skeleton';

interface LinhaDeProgressoProps {
  dominados: number;
  total: number;
  carregando?: boolean;
}

export function LinhaDeProgresso({ dominados, total, carregando = false }: LinhaDeProgressoProps) {
  const porcentagem = total === 0 ? 0 : Math.round((dominados / total) * 100);

  return (
    <div className="flex flex-col gap-2 px-4 pt-3 md:px-8 md:pt-3.5">
      <div className="flex items-center md:h-4 justify-between text-xs text-muted-foreground">
        <span>
          Progresso<span className="max-md:hidden"> do quadro</span>
        </span>
        {carregando ? (
          <span className="depois-da-espera">
            <Skeleton className="h-2.5 w-[150px]" />
          </span>
        ) : (
          <span className="font-mono">
            <span className="text-foreground">{dominados}</span> de {total} dominados
            <span className="max-md:hidden"> · {porcentagem}%</span>
          </span>
        )}
      </div>
      <div
        role="progressbar"
        aria-label={carregando ? 'Carregando o progresso' : `${dominados} de ${total} dominados`}
        aria-valuemin={0}
        aria-valuemax={carregando ? undefined : total}
        aria-valuenow={carregando ? undefined : dominados}
        className="h-0.5 overflow-hidden rounded-xs bg-border"
      >
        <div
          className="h-full bg-foreground transition-[width] duration-painel ease-entrada"
          style={{ width: `${porcentagem}%` }}
        />
      </div>
    </div>
  );
}
