import { cn } from 'cn';
import { CheckDeDominado } from '@/components/CheckDeDominado';
import { TagChip } from '@/components/TagChip';
import type { CorDeTag } from '@/lib/coresDeTag';

interface CartaoDaPrevia {
  titulo: string;
  tag: string;
  cor: CorDeTag;
}

const QUERO_APRENDER: CartaoDaPrevia[] = [
  { titulo: 'Acordes com pestana', tag: 'Violão', cor: 'laranja' },
  { titulo: 'Crase sem medo', tag: 'Português', cor: 'ambar' },
  { titulo: 'Fotografia no modo manual', tag: 'Fotografia', cor: 'ciano' },
  { titulo: 'Inglês para viagem', tag: 'Inglês', cor: 'azul' },
];

const ESTUDANDO: CartaoDaPrevia[] = [
  { titulo: 'Anatomia do coração', tag: 'Medicina', cor: 'vermelho' },
  { titulo: 'Treino de corrida 5 km', tag: 'Corrida', cor: 'rosa' },
  { titulo: 'Escalas maiores', tag: 'Violão', cor: 'laranja' },
];

const DOMINEI_ACIMA: CartaoDaPrevia = { titulo: 'Reserva de emergência', tag: 'Finanças', cor: 'verde' };

const DOMINEI_ABAIXO: CartaoDaPrevia[] = [
  { titulo: 'Docker Compose', tag: 'Programação', cor: 'violeta' },
  { titulo: 'Juros compostos', tag: 'Finanças', cor: 'verde' },
];

function CartaoMini({ titulo, tag, cor, dominado = false }: CartaoDaPrevia & { dominado?: boolean }) {
  return (
    <div className="flex flex-col items-start gap-1.5 rounded-[7px] border border-border bg-card p-2.5">
      <span className="flex w-full items-center gap-1.5 text-[13px] leading-[1.35]">
        {dominado && <CheckDeDominado mini />}
        <span className={cn('truncate', !dominado && 'font-medium')}>{titulo}</span>
      </span>
      <TagChip tamanho="mini" nome={tag} cor={cor} />
    </div>
  );
}

function CartaoFlutuando() {
  return (
    <div className="relative h-[66px]">
      <div className="absolute inset-x-0 -top-[5px] h-0.5 rounded-xs bg-foreground" />
      <div className="absolute top-1 -right-1.5 left-1.5 flex rotate-2 flex-col items-start gap-1.5 rounded-[7px] border border-border-strong bg-card p-2.5 shadow-preview">
        <span className="text-[13px] leading-[1.35] font-medium whitespace-nowrap">Verbos irregulares</span>
        <TagChip tamanho="mini" nome="Inglês" cor="azul" />
      </div>
    </div>
  );
}

function ColunaMini({
  titulo,
  quantidade,
  destino = false,
  children,
}: {
  titulo: string;
  quantidade: number;
  destino?: boolean;
  children: React.ReactNode;
}) {
  return (
    <div
      className={cn(
        '-m-1.5 flex min-w-0 flex-col gap-2 rounded-lg p-1.5',
        destino && 'bg-muted outline-1 -outline-offset-1 outline-border-strong outline-dashed',
      )}
    >
      <div className="flex items-baseline gap-1.5 px-0.5 pb-0.5">
        <span className="text-xs font-medium tracking-[-0.01em] whitespace-nowrap">{titulo}</span>
        <span className="font-mono text-[11px] text-muted-foreground">{quantidade}</span>
      </div>
      {children}
    </div>
  );
}

export function PreviaDoQuadro() {
  return (
    <div className="flex flex-col gap-3.5 rounded-xl border border-border bg-background p-4">
      <div className="flex items-center gap-2.5 px-0.5">
        <span className="font-mono text-[11px] text-muted-foreground">12 de 30 dominados</span>
        <span className="h-0.5 flex-1 overflow-hidden rounded-xs bg-border">
          <span className="block h-full w-[40%] bg-foreground" />
        </span>
      </div>
      <div className="grid grid-cols-3 gap-3">
        <ColunaMini titulo="Quero aprender" quantidade={11}>
          {QUERO_APRENDER.map((cartao) => (
            <CartaoMini key={cartao.titulo} {...cartao} />
          ))}
        </ColunaMini>
        <ColunaMini titulo="Estudando" quantidade={7}>
          <div className="h-[66px] rounded-[7px] border border-dashed border-border-strong" />
          {ESTUDANDO.map((cartao) => (
            <CartaoMini key={cartao.titulo} {...cartao} />
          ))}
        </ColunaMini>
        <ColunaMini titulo="Dominei" quantidade={12} destino>
          <CartaoMini {...DOMINEI_ACIMA} dominado />
          <CartaoFlutuando />
          {DOMINEI_ABAIXO.map((cartao) => (
            <CartaoMini key={cartao.titulo} {...cartao} dominado />
          ))}
        </ColunaMini>
      </div>
    </div>
  );
}
