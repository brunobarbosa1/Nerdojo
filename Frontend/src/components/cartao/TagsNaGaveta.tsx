import { Plus, X } from 'lucide-react';
import { useRef, useState } from 'react';
import type { Tag } from '@/api/quadro';
import { TagChip } from '@/components/TagChip';
import { Command, CommandInput, CommandList } from '@/components/ui/command';
import { Dialog, DialogCloseButton, DialogContent, DialogTitle } from '@/components/ui/dialog';
import { SugestoesDeTag } from './SugestoesDeTag';
import { TAMANHO_MAXIMO_DO_NOME_DA_TAG, MAXIMO_DE_TAGS_NO_CARTAO } from '@/lib/limites';
import { useSeletorDeTags } from './useSeletorDeTags';

interface TagsNaGavetaProps {
  aplicadas: Tag[];
  aoMudar: (tagIds: string[]) => void;
}

function BuscaDeTags({ campo, aplicadas, aoMudar }: TagsNaGavetaProps & { campo: React.Ref<HTMLInputElement> }) {
  const { texto, setTexto, sugestoes } = useSeletorDeTags(aplicadas, aoMudar);

  return (
    <Command shouldFilter={false} label="Adicionar tag" className="min-h-0 flex-1">
      <CommandInput
        ref={campo}
        placeholder="Buscar tag…"
        aria-label="Buscar tag"
        maxLength={TAMANHO_MAXIMO_DO_NOME_DA_TAG}
        value={texto}
        className="h-14 border-t [&_input]:text-base"
        onValueChange={setTexto}
      />
      <CommandList label="Tags" className="min-h-0 flex-1">
        <SugestoesDeTag {...sugestoes} />
      </CommandList>
    </Command>
  );
}

export function TagsNaGaveta({ aplicadas, aoMudar }: TagsNaGavetaProps) {
  const [adicionando, setAdicionando] = useState(false);
  const campoDeBusca = useRef<HTMLInputElement>(null);

  return (
    <div className="flex flex-wrap items-center gap-1.5">
      {aplicadas.map((tag) => (
        <TagChip key={tag.id} nome={tag.nome} cor={tag.cor} className="h-[30px] rounded-[7px] pr-0 pl-2.5 text-[13px]">
          <button
            type="button"
            aria-label={`Remover tag ${tag.nome}`}
            className="relative flex h-[30px] w-8 shrink-0 items-center justify-center after:absolute after:-inset-y-[7px] after:-inset-x-1.5"
            onClick={() => {
              aoMudar(aplicadas.map(({ id }) => id).filter((id) => id !== tag.id));
            }}
          >
            <X size={13} strokeWidth={2} aria-hidden />
          </button>
        </TagChip>
      ))}
      {aplicadas.length >= MAXIMO_DE_TAGS_NO_CARTAO ? (
        <span className="text-[13px] text-muted-foreground">Máximo de 10 tags</span>
      ) : (
        <button
          type="button"
          className="relative flex h-[30px] items-center gap-1.5 rounded-[7px] border border-dashed border-border-strong px-2.5 text-[13px] font-medium text-muted-foreground after:absolute after:-inset-y-2 after:inset-x-0"
          onClick={() => {
            setAdicionando(true);
          }}
        >
          <Plus size={13} strokeWidth={1.75} aria-hidden />
          Adicionar tag
        </button>
      )}
      <Dialog open={adicionando} onOpenChange={setAdicionando}>
        <DialogContent
          aria-describedby={undefined}
          onOpenAutoFocus={(evento) => {
            evento.preventDefault();
            campoDeBusca.current?.focus();
          }}
          className="inset-0 h-dvh max-h-none max-w-none translate-x-0 translate-y-0 rounded-none border-0"
        >
          <div className="flex h-14 shrink-0 items-center justify-between pr-2 pl-5">
            <DialogTitle className="text-base font-medium tracking-normal">Adicionar tag</DialogTitle>
            <DialogCloseButton className="size-11" />
          </div>
          <BuscaDeTags
            campo={campoDeBusca}
            aplicadas={aplicadas}
            aoMudar={(tagIds) => {
              aoMudar(tagIds);
              setAdicionando(false);
            }}
          />
        </DialogContent>
      </Dialog>
    </div>
  );
}
