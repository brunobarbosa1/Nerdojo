import { cn } from 'cn';
import { Plus } from 'lucide-react';
import type { Cartao } from '@/api/quadro';
import { Button } from '@/components/ui/button';
import { rotuloDaColuna, type Coluna as IdDaColuna } from '@/lib/colunas';
import type { Arrasto } from './AreaDeArrasto';
import { AtalhoSoOTitulo } from './AtalhoSoOTitulo';
import { CompositorDeCartao } from './CompositorDeCartao';
import { contador } from './contador';
import { ListaDeCartoes } from './ListaDeCartoes';

export interface ColunaProps {
  coluna: IdDaColuna;
  cartoes: Cartao[];
  total: number;
  filtrado: boolean;
  arrasto: Arrasto | null;
  compondo: boolean;
  somenteCabecalho: boolean;
  aoCompor: (coluna: IdDaColuna | null) => void;
  aoCriar: (cartaoId: string) => void;
  aoDetalhar: (coluna: IdDaColuna, titulo: string) => void;
  aoAbrir: (cartaoId: string) => void;
}

export function CabecalhoDaColuna({ rotulo, children }: { rotulo: string; children: React.ReactNode }) {
  return (
    <div className="flex items-baseline gap-2.5 px-0.5">
      <h2 className="text-[28px] leading-[1.1] font-light tracking-[-0.04em] whitespace-nowrap">{rotulo}</h2>
      {children}
    </div>
  );
}

export function Coluna(props: ColunaProps) {
  const { coluna, cartoes, total, filtrado, arrasto, compondo, somenteCabecalho } = props;
  const { aoCompor, aoCriar, aoDetalhar, aoAbrir } = props;
  const rotulo = rotuloDaColuna(coluna);

  return (
    <section
      aria-label={rotulo}
      className={cn(
        '-m-2.5 flex min-w-0 flex-col gap-4 rounded-xl p-2.5 outline-1 -outline-offset-1 outline-transparent outline-dashed',
        arrasto?.destino.coluna === coluna && 'bg-muted outline-border-strong',
      )}
    >
      <CabecalhoDaColuna rotulo={rotulo}>
        <span
          data-contador={coluna}
          className="inline-block font-mono text-[13px] whitespace-nowrap text-muted-foreground"
        >
          {contador({ visiveis: cartoes.length, total, filtrado })}
        </span>
      </CabecalhoDaColuna>
      <div className="relative flex flex-col gap-2.5">
        <ListaDeCartoes coluna={coluna} cartoes={cartoes} vazia={total === 0} arrasto={arrasto} aoAbrir={aoAbrir} />
        {!somenteCabecalho && (
          <div data-peca={`rodape-${coluna}`} className="flex flex-col">
            {compondo ? (
              <CompositorDeCartao
                coluna={coluna}
                aoCriar={aoCriar}
                aoFechar={() => {
                  aoCompor(null);
                }}
                aoDetalhar={(titulo) => {
                  aoDetalhar(coluna, titulo);
                }}
              />
            ) : (
              <>
                <Button
                  variant="ghost"
                  aria-label={`Novo cartão em ${rotulo}`}
                  className="h-9 justify-start px-2.5"
                  onClick={() => {
                    aoDetalhar(coluna, '');
                  }}
                >
                  <Plus size={15} strokeWidth={1.5} aria-hidden />
                  Novo cartão
                </Button>
                <AtalhoSoOTitulo coluna={coluna} className="justify-start pl-[33px]" aoCompor={aoCompor} />
              </>
            )}
          </div>
        )}
      </div>
    </section>
  );
}
