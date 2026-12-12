import { Command as CommandPrimitive } from 'cmdk';
import { X } from 'lucide-react';
import { useRef, useState } from 'react';
import { TagChip } from '@/components/TagChip';
import { Command, CommandList } from '@/components/ui/command';
import { MAXIMO_DE_TAGS_NO_CARTAO, TAMANHO_MAXIMO_DO_NOME_DA_TAG } from '@/lib/limites';
import { ITEM_DE_CRIACAO, ListaDeTags } from './ListaDeTags';
import { useSeletorDeTags, type EscolhaDeTags } from './useSeletorDeTags';

export function SeletorDeTags(escolha: EscolhaDeTags) {
  const { texto, setTexto, limpar, cheio, remover, trocarCor, lista } = useSeletorDeTags(escolha);
  const [aberta, setAberta] = useState(false);
  const [emDestaque, setEmDestaque] = useState('');
  const campo = useRef<HTMLInputElement>(null);

  const abrir = () => {
    setAberta(true);
  };

  const fechar = () => {
    setAberta(false);
    setEmDestaque('');
  };

  return (
    <Command
      shouldFilter={false}
      label="Tags"
      value={emDestaque}
      className="relative z-10"
      onValueChange={setEmDestaque}
      onBlur={(evento) => {
        if (!evento.currentTarget.contains(evento.relatedTarget)) {
          fechar();
        }
      }}
    >
      <div
        className="flex min-h-11 cursor-text flex-wrap items-center gap-1.5 rounded-lg border border-border bg-card px-2 py-1.5 focus-within:border-border-strong focus-within:shadow-halo"
        onClick={({ target, currentTarget }) => {
          if (target === currentTarget) {
            campo.current?.focus();
          }
        }}
      >
        {escolha.aplicadas.map((tag) => (
          <TagChip key={tag.id} nome={tag.nome} cor={tag.cor} className="h-[26px] pr-1 pl-[9px] text-[12.5px]">
            <button
              type="button"
              aria-label={`Remover tag ${tag.nome}`}
              className="flex size-[18px] shrink-0 items-center justify-center rounded-sm"
              onClick={() => {
                remover(tag.id);
              }}
            >
              <X size={7} strokeWidth={2} aria-hidden />
            </button>
          </TagChip>
        ))}
        <CommandPrimitive.Input
          ref={campo}
          value={texto}
          maxLength={TAMANHO_MAXIMO_DO_NOME_DA_TAG}
          placeholder={cheio ? `Máximo de ${MAXIMO_DE_TAGS_NO_CARTAO} tags` : undefined}
          aria-expanded={aberta}
          data-lista-aberta={aberta}
          className="h-[26px] min-w-[120px] flex-1 bg-transparent px-1 text-sm outline-none placeholder:text-muted-foreground"
          onValueChange={(novo) => {
            setTexto(novo);
            abrir();
          }}
          onFocus={abrir}
          onClick={abrir}
          onKeyDown={(evento) => {
            if (evento.key === 'Escape') {
              limpar();
              fechar();
            } else if (evento.key === 'Tab' && !evento.shiftKey && aberta && emDestaque === ITEM_DE_CRIACAO) {
              evento.preventDefault();
              trocarCor();
            } else if (!aberta && ['Enter', 'ArrowDown', 'ArrowUp'].includes(evento.key)) {
              evento.preventDefault();
              abrir();
            }
          }}
        />
      </div>
      {aberta && (
        <CommandList
          label="Tags da conta"
          aria-multiselectable
          className="absolute inset-x-0 top-[calc(100%+6px)] max-h-[320px] origin-top scale-100 transition-[scale,opacity] duration-padrao ease-entrada starting:scale-96 starting:opacity-0 rounded-[10px] border border-border bg-popover shadow-floating"
          onMouseDown={(evento) => {
            evento.preventDefault();
          }}
        >
          <ListaDeTags {...lista} />
        </CommandList>
      )}
    </Command>
  );
}
