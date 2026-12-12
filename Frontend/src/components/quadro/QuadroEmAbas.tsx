import { cn } from 'cn';
import { Plus } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { createPortal } from 'react-dom';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { COLUNA_ROLAVEL } from '@/hooks/useRolou';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import type { ColunaProps } from './Coluna';
import { AtalhoSoOTitulo } from './AtalhoSoOTitulo';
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
  lugarDasAbas: HTMLElement | null;
}

export function QuadroEmAbas({ colunaCom, semResultado, lugarDasAbas }: QuadroEmAbasProps) {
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
    paineis.current?.scrollTo({ left: COLUNAS.findIndex(({ id }) => id === coluna) * largura });
  };

  return (
    <Tabs value={ativa} activationMode="manual" className="flex min-h-0 flex-1 flex-col">
      {lugarDasAbas &&
        createPortal(
          <TabsList aria-label="Colunas" className="mt-2">
            {COLUNAS.map(({ id, rotulo }) => {
              const { cartoes, total, filtrado } = colunaCom(id);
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
                  <span data-contador={id} className="inline-block font-mono text-xs font-normal text-muted-foreground">
                    {contador({ visiveis: cartoes.length, total, filtrado })}
                  </span>
                </TabsTrigger>
              );
            })}
          </TabsList>,
          lugarDasAbas,
        )}
      {semResultado ? (
        <div className="flex-1 overflow-y-auto p-4 pt-[calc(var(--altura-do-topo)+16px)]">{semResultado}</div>
      ) : (
        <div
          ref={paineis}
          className="flex min-h-0 flex-1 snap-x snap-mandatory overflow-x-auto overflow-y-hidden overscroll-x-contain scroll-smooth [scrollbar-width:none]"
          onScroll={({ currentTarget }) => {
            const visivel = COLUNAS[Math.round(currentTarget.scrollLeft / currentTarget.clientWidth)];
            if (visivel && visivel.id !== ativa) {
              setAtiva(visivel.id);
            }
          }}
        >
          {COLUNAS.map(({ id }) => {
            const { cartoes, total, arrasto, compondo, aoCompor, aoCriar, aoDetalhar, aoAbrir } = colunaCom(id);
            return (
              <TabsContent
                key={id}
                value={id}
                forceMount
                aria-labelledby={`aba-${id}`}
                tabIndex={-1}
                data-slot={COLUNA_ROLAVEL}
                className={cn(
                  'relative flex w-full shrink-0 snap-start snap-always scroll-pt-[calc(var(--altura-do-topo)+16px)] flex-col gap-2.5 overflow-y-auto p-4 pt-[calc(var(--altura-do-topo)+16px)] pb-28 outline-none',
                  arrasto && 'overscroll-y-contain',
                )}
              >
                <ListaDeCartoes coluna={id} cartoes={cartoes} vazia={total === 0} arrasto={arrasto} aoAbrir={aoAbrir} />
                <div data-peca={`rodape-${id}`} className="flex flex-col gap-2.5">
                  {compondo ? (
                    <CompositorDeCartao
                      coluna={id}
                      aoCriar={aoCriar}
                      aoDetalhar={(titulo) => {
                        aoDetalhar(id, titulo);
                      }}
                      aoFechar={() => {
                        aoCompor(null);
                      }}
                    />
                  ) : (
                    <AtalhoSoOTitulo coluna={id} className="h-11 self-start px-3" aoCompor={aoCompor} />
                  )}
                  <IndicadorDePagina ativa={ativa} />
                  {mostrarDica && (
                    <span className="text-center text-xs text-muted-foreground">Deslize para trocar de coluna</span>
                  )}
                </div>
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
            daAtiva.aoDetalhar(ativa, '');
          }}
        >
          <Plus size={24} strokeWidth={1.5} aria-hidden />
        </button>
      )}
    </Tabs>
  );
}
