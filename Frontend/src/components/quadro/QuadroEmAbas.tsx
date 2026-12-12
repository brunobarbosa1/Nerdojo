import { cn } from 'cn';
import { Plus } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import type { ColunaProps } from './Coluna';
import { CompositorDeCartao } from './CompositorDeCartao';
import { contador } from './contador';
import { ListaDeCartoes } from './ListaDeCartoes';
import { useDicaDeDeslize } from './useDicaDeDeslize';

function IndicadorDePagina({ ativa }: { ativa: Coluna }) {
  return (
    <div aria-hidden className="flex justify-center gap-1.5 pt-1.5">
      {COLUNAS.map(({ id }) => (
        <span
          key={id}
          className={cn('h-1.5 rounded-full', id === ativa ? 'w-[18px] bg-foreground' : 'w-1.5 bg-border-strong')}
        />
      ))}
    </div>
  );
}

interface QuadroEmAbasProps {
  colunaCom: (coluna: Coluna) => ColunaProps;
  semResultado: React.ReactNode;
}

export function QuadroEmAbas({ colunaCom, semResultado }: QuadroEmAbasProps) {
  const [ativa, setAtiva] = useState<Coluna>('QueroAprender');
  const paineis = useRef<HTMLDivElement>(null);
  const mostrarDica = useDicaDeDeslize();
  const daAtiva = colunaCom(ativa);
  const rotuloDaAtiva = COLUNAS.find(({ id }) => id === ativa)?.rotulo ?? '';

  useEffect(() => {
    document.getElementById(`aba-${ativa}`)?.scrollIntoView({ block: 'nearest', inline: 'nearest' });
  }, [ativa, daAtiva.filtrado]);

  const irPara = (coluna: Coluna) => {
    const largura = paineis.current?.clientWidth ?? 0;
    paineis.current?.scrollTo({ left: COLUNAS.findIndex(({ id }) => id === coluna) * largura, behavior: 'smooth' });
  };

  return (
    <Tabs value={ativa} activationMode="manual" className="mt-2 flex min-h-0 flex-1 flex-col">
      <TabsList aria-label="Colunas">
        {COLUNAS.map(({ id, rotulo }) => {
          const { cartoes, total, filtrado, arrasto } = colunaCom(id);
          return (
            <TabsTrigger
              key={id}
              value={id}
              id={`aba-${id}`}
              onMouseDown={(evento) => {
                evento.preventDefault();
              }}
              onClick={() => {
                irPara(id);
              }}
            >
              {rotulo}
              <span className="font-mono text-xs font-normal text-muted-foreground">
                {contador({ coluna: id, visiveis: cartoes.length, total, filtrado, arrasto })}
              </span>
            </TabsTrigger>
          );
        })}
      </TabsList>
      {semResultado ? (
        <div className="flex-1 p-4">{semResultado}</div>
      ) : (
        <div
          ref={paineis}
          className="flex min-h-0 flex-1 snap-x snap-mandatory overflow-x-auto overflow-y-hidden overscroll-x-contain [scrollbar-width:none]"
          onScroll={({ currentTarget }) => {
            const visivel = COLUNAS[Math.round(currentTarget.scrollLeft / currentTarget.clientWidth)];
            if (visivel && visivel.id !== ativa) {
              setAtiva(visivel.id);
            }
          }}
        >
          {COLUNAS.map(({ id }) => {
            const { cartoes, total, arrasto, compondo, aoCompor, aoCriar, aoAbrir } = colunaCom(id);
            return (
              <TabsContent
                key={id}
                value={id}
                forceMount
                aria-labelledby={`aba-${id}`}
                tabIndex={-1}
                className="flex w-full shrink-0 snap-start snap-always flex-col gap-2.5 overflow-y-auto p-4 pb-28 outline-none"
              >
                <ListaDeCartoes coluna={id} cartoes={cartoes} vazia={total === 0} arrasto={arrasto} aoAbrir={aoAbrir} />
                {compondo && (
                  <CompositorDeCartao
                    coluna={id}
                    aoCriar={aoCriar}
                    aoFechar={() => {
                      aoCompor(null);
                    }}
                  />
                )}
                <IndicadorDePagina ativa={ativa} />
                {mostrarDica && (
                  <span className="text-center text-xs text-muted-foreground">Deslize para trocar de coluna</span>
                )}
              </TabsContent>
            );
          })}
        </div>
      )}
      {!semResultado && !daAtiva.compondo && (
        <button
          type="button"
          aria-label={`Novo cartão em ${rotuloDaAtiva}`}
          className="fixed right-5 bottom-[calc(28px+env(safe-area-inset-bottom))] z-30 flex size-14 items-center justify-center rounded-full bg-primary text-primary-foreground shadow-fab"
          onClick={() => {
            daAtiva.aoCompor(ativa);
          }}
        >
          <Plus size={24} strokeWidth={1.5} aria-hidden />
        </button>
      )}
    </Tabs>
  );
}
