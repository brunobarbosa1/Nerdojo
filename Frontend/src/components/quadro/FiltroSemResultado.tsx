import { SearchX } from 'lucide-react';
import type { Tag } from '@/api/quadro';
import { Button } from '@/components/ui/button';

export function FiltroSemResultado({ selecionadas, aoLimpar }: { selecionadas: Tag[]; aoLimpar: () => void }) {
  const [unica, ...outras] = selecionadas;

  return (
    <div
      role="status"
      className="col-span-full flex flex-col items-center gap-2.5 rounded-xl border border-dashed border-border-strong px-6 py-[72px] text-center"
    >
      <SearchX size={28} strokeWidth={1.25} className="text-muted-foreground" aria-hidden />
      <span className="text-lg leading-[normal] font-normal tracking-[-0.02em] wrap-anywhere">
        Nenhum cartão com {unica && outras.length === 0 ? `a tag ${unica.nome}` : 'essas tags'}
      </span>
      <span className="text-[13px] text-muted-foreground">
        Escolha outra tag ou limpe o filtro para ver o quadro inteiro.
      </span>
      <Button variant="outline" size="sm" className="mt-2 max-md:h-11 max-md:px-4" onClick={aoLimpar}>
        Limpar filtro
      </Button>
    </div>
  );
}
