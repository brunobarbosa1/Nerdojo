import { Command as CommandPrimitive } from 'cmdk';
import { X } from 'lucide-react';
import { useState } from 'react';
import type { Tag } from '@/api/quadro';
import { TagChip } from '@/components/TagChip';
import { Command, CommandList } from '@/components/ui/command';
import { SugestoesDeTag } from './SugestoesDeTag';
import { TAMANHO_MAXIMO_DO_NOME_DA_TAG, MAXIMO_DE_TAGS_NO_CARTAO } from '@/lib/limites';
import { useSeletorDeTags } from './useSeletorDeTags';

interface SeletorDeTagsProps {
  aplicadas: Tag[];
  aoMudar: (tagIds: string[]) => void;
}

export function SeletorDeTags({ aplicadas, aoMudar }: SeletorDeTagsProps) {
  const { texto, setTexto, limpar, trocarCor, sugestoes } = useSeletorDeTags(aplicadas, aoMudar);
  const [focado, setFocado] = useState(false);
  const cheio = aplicadas.length >= MAXIMO_DE_TAGS_NO_CARTAO;
  const aberta = focado && !cheio && texto.trim() !== '' && (sugestoes.podeCriar || sugestoes.parecidas.length > 0);

  return (
    <Command
      shouldFilter={false}
      label="Tags"
      className="relative z-10"
      onBlur={(evento) => {
        if (!evento.currentTarget.contains(evento.relatedTarget)) {
          setFocado(false);
        }
      }}
    >
      <div className="flex min-h-11 flex-wrap items-center gap-1.5 rounded-lg border border-border bg-card px-2 py-1.5 focus-within:border-border-strong focus-within:shadow-halo">
        {aplicadas.map((tag) => (
          <TagChip key={tag.id} nome={tag.nome} cor={tag.cor} className="h-[26px] pr-1 pl-[9px] text-[12.5px]">
            <button
              type="button"
              aria-label={`Remover tag ${tag.nome}`}
              className="flex size-[18px] shrink-0 items-center justify-center rounded-sm"
              onClick={() => {
                aoMudar(aplicadas.map((outra) => outra.id).filter((outroId) => outroId !== tag.id));
              }}
            >
              <X size={7} strokeWidth={2} aria-hidden />
            </button>
          </TagChip>
        ))}
        <CommandPrimitive.Input
          value={texto}
          disabled={cheio}
          maxLength={TAMANHO_MAXIMO_DO_NOME_DA_TAG}
          placeholder={cheio ? 'Máximo de 10 tags' : undefined}
          data-lista-aberta={aberta}
          className="h-[26px] min-w-[120px] flex-1 bg-transparent px-1 text-sm outline-none placeholder:text-muted-foreground"
          onValueChange={setTexto}
          onFocus={() => {
            setFocado(true);
          }}
          onKeyDown={(evento) => {
            if (evento.key === 'Escape') {
              limpar();
            } else if (evento.key === 'Tab' && !evento.shiftKey && aberta && sugestoes.podeCriar) {
              evento.preventDefault();
              trocarCor();
            } else if (evento.key === 'Enter' && !aberta) {
              evento.preventDefault();
            }
          }}
        />
      </div>
      {aberta && (
        <CommandList
          label="Sugestões de tags"
          className="absolute inset-x-0 top-[calc(100%+6px)] max-h-[320px] rounded-[10px] border border-border bg-popover shadow-floating"
          onMouseDown={(evento) => {
            evento.preventDefault();
          }}
        >
          <SugestoesDeTag {...sugestoes} />
        </CommandList>
      )}
    </Command>
  );
}
