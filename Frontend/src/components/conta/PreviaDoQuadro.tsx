import { cn } from 'cn';
import { CheckDeDominado } from '@/components/CheckDeDominado';
import { TagChip } from '@/components/TagChip';
import { montarPrevia, type Peca } from './roteiroDaPrevia';
import { useDeslocamento } from './useDeslocamento';

function CartaoMini({ cartao, carregado, dominado, saindo }: Omit<Peca, 'chave'>) {
  if (!cartao) {
    return <div className="h-[66px] rounded-[7px] border border-dashed border-border-strong" />;
  }
  return (
    <div
      className={cn(
        'flex flex-col items-start gap-1.5 rounded-[7px] border border-border bg-card p-2.5 transition-[opacity,rotate,translate,box-shadow,border-color] duration-painel starting:translate-0 starting:rotate-0 starting:shadow-none',
        carregado ? 'translate-x-1.5 translate-y-1 rotate-2 border-border-strong shadow-preview' : 'starting:opacity-0',
        saindo && 'opacity-0',
      )}
    >
      <span className="flex w-full items-center gap-1.5 text-[13px] leading-[1.35]">
        {dominado && (
          <span className="transition-[scale] duration-painel starting:scale-0">
            <CheckDeDominado mini />
          </span>
        )}
        <span className={cn('truncate', !dominado && 'font-medium')}>{cartao.titulo}</span>
      </span>
      <TagChip tamanho="mini" nome={cartao.tag} cor={cartao.cor} />
    </div>
  );
}

interface ColunaMiniProps {
  titulo: string;
  quantidade: number;
  destino: boolean;
  pecas: Peca[];
}

function ColunaMini({ titulo, quantidade, destino, pecas }: ColunaMiniProps) {
  return (
    <div
      className={cn(
        '-m-1.5 flex min-w-0 flex-col gap-2 rounded-lg p-1.5 outline-1 -outline-offset-1 outline-dashed transition-colors duration-painel',
        destino ? 'bg-muted outline-border-strong' : 'outline-transparent',
      )}
    >
      <div className="flex items-baseline gap-1.5 px-0.5 pb-0.5">
        <span className="text-xs font-medium tracking-[-0.01em] whitespace-nowrap">{titulo}</span>
        <span className="font-mono text-[11px] text-muted-foreground">{quantidade}</span>
      </div>
      {pecas.map(({ chave, ...peca }) => (
        <div key={chave} className="relative">
          {peca.carregado && (
            <div className="absolute inset-x-0 -top-[5px] h-0.5 rounded-xs bg-foreground transition-opacity delay-(--duracao-painel) duration-padrao starting:opacity-0" />
          )}
          <div data-peca={chave} className={cn(peca.carregado && 'relative z-10 h-[66px]')}>
            <CartaoMini {...peca} />
          </div>
        </div>
      ))}
    </div>
  );
}

export function PreviaDoQuadro({ passo }: { passo: number }) {
  const area = useDeslocamento(passo);
  const { dominados, total, destino, aprender, estudando, dominei } = montarPrevia(passo);

  return (
    <div className="flex flex-col gap-3.5 rounded-xl border border-border bg-background p-4">
      <div className="flex items-center gap-2.5 px-0.5">
        <span className="font-mono text-[11px] text-muted-foreground">
          {dominados} de {total} dominados
        </span>
        <span className="h-0.5 flex-1 overflow-hidden rounded-xs bg-border">
          <span
            className="block h-full bg-foreground transition-[width] duration-acesso"
            style={{ width: `${(dominados / total) * 100}%` }}
          />
        </span>
      </div>
      <div ref={area} className="grid min-h-[310px] grid-cols-3 gap-3">
        <ColunaMini titulo="Quero aprender" destino={false} {...aprender} />
        <ColunaMini titulo="Estudando" destino={destino === 'Estudando'} {...estudando} />
        <ColunaMini titulo="Dominei" destino={destino === 'Dominei'} {...dominei} />
      </div>
    </div>
  );
}
