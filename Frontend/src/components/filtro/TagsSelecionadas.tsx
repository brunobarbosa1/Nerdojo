import { X } from 'lucide-react';
import type { Tag } from '@/api/quadro';
import { TagChip } from '@/components/TagChip';
import { Button } from '@/components/ui/button';

interface TagsSelecionadasProps {
  selecionadas: Tag[];
  aoFiltrar: (tagIds: string[]) => void;
}

export function TagsSelecionadas({ selecionadas, aoFiltrar }: TagsSelecionadasProps) {
  const ids = selecionadas.map(({ id }) => id);

  return (
    <>
      {selecionadas.map(({ id, nome, cor }) => (
        <TagChip
          key={id}
          nome={nome}
          cor={cor}
          className="h-7 shrink-0 rounded-full pr-1 pl-2.5 text-[12.5px] max-md:h-11 max-md:pr-0 max-md:pl-3.5"
        >
          <button
            type="button"
            aria-label={`Remover filtro ${nome}`}
            className="flex size-5 shrink-0 items-center justify-center rounded-full max-md:size-11"
            onClick={() => {
              aoFiltrar(ids.filter((outro) => outro !== id));
            }}
          >
            <X strokeWidth={2} className="size-3.5 md:size-2" aria-hidden />
          </button>
        </TagChip>
      ))}
      <Button
        variant="ghost"
        className="h-7 rounded-md px-2 text-[12.5px] max-md:h-11 max-md:px-3"
        onClick={() => {
          aoFiltrar([]);
        }}
      >
        Limpar
      </Button>
    </>
  );
}
