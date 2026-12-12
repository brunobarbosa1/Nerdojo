import { cn } from 'cn';
import { Skeleton } from '@/components/ui/skeleton';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import { CabecalhoDaColuna } from './Coluna';
import { LinhaDeProgresso } from './LinhaDeProgresso';

const LARGURAS_DOS_TITULOS: Record<Coluna, string[]> = {
  QueroAprender: ['72%', '58%', '80%'],
  Estudando: ['72%', '58%'],
  Dominei: ['72%', '58%', '80%'],
};

function CartaoEsqueleto({ larguraDoTitulo }: { larguraDoTitulo: string }) {
  return (
    <div className="flex flex-col gap-2.5 rounded-[10px] border border-border bg-card p-4 md:rounded-lg">
      <Skeleton className="h-3" style={{ width: larguraDoTitulo }} />
      <Skeleton className="mt-1 h-2" />
      <Skeleton className="h-2 w-[64%]" />
      <span className="mt-1 flex gap-1.5">
        <Skeleton className="h-5 w-14" />
        <Skeleton className="h-5 w-11" />
      </span>
    </div>
  );
}

export function QuadroCarregando() {
  return (
    <>
      <LinhaDeProgresso dominados={0} total={0} carregando />
      <main aria-busy className="grid flex-1 items-start gap-6 px-4 py-6 md:grid-cols-3 md:px-8 md:pt-8 md:pb-7">
        {COLUNAS.map(({ id, rotulo }, indice) => (
          <section
            key={id}
            aria-label={rotulo}
            className={cn('flex min-w-0 flex-col gap-4', indice > 0 && 'max-md:hidden')}
          >
            <CabecalhoDaColuna rotulo={rotulo}>
              <Skeleton className="h-3 w-[18px]" />
            </CabecalhoDaColuna>
            <div aria-hidden className="flex flex-col gap-2.5">
              {LARGURAS_DOS_TITULOS[id].map((largura) => (
                <CartaoEsqueleto key={largura} larguraDoTitulo={largura} />
              ))}
            </div>
          </section>
        ))}
      </main>
    </>
  );
}
