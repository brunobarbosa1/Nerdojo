import { cn } from 'cn';
import { ListFilter } from 'lucide-react';
import { useState } from 'react';
import type { Tag } from '@/api/quadro';
import { useQuadro } from '@/components/quadro/contexto';
import { ID_DO_FILTRO } from '@/components/quadro/idsDosCampos';
import { Kbd } from '@/components/Kbd';
import { PontoDaTag } from '@/components/TagChip';
import { Command, CommandInput, CommandItem, CommandList } from '@/components/ui/command';
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover';
import { Drawer, DrawerContent, DrawerTitle, DrawerTrigger } from '@/components/ui/drawer';
import { useIsMobile } from '@/hooks/useIsMobile';
import { contem } from '@/lib/texto';
import { CaixaMarcada } from './CaixaMarcada';

interface FiltroDeTagsProps {
  selecionadas: Tag[];
  aberto: boolean;
  aoAbrir: (aberto: boolean) => void;
  aoFiltrar: (tagIds: string[]) => void;
  aoGerenciar: () => void;
}

const emOrdemAlfabetica = (a: Tag, b: Tag) => a.nome.localeCompare(b.nome, 'pt-BR');

function ListaDoFiltro({ selecionadas, aoFiltrar, aoGerenciar }: Omit<FiltroDeTagsProps, 'aberto' | 'aoAbrir'>) {
  const { tags } = useQuadro();
  const [busca, setBusca] = useState('');
  const [primeiras] = useState(selecionadas);
  const marcadas = new Set(selecionadas.map(({ id }) => id));
  const doTopo = new Set(primeiras.map(({ id }) => id));
  const encontradas = [
    ...primeiras.flatMap(({ id }) => tags.find((tag) => tag.id === id) ?? []),
    ...tags.filter(({ id }) => !doTopo.has(id)).sort(emOrdemAlfabetica),
  ].filter(({ nome }) => contem(nome, busca));

  return (
    <Command shouldFilter={false} label="Filtrar por tags" className="min-h-0">
      <CommandInput
        placeholder="Buscar tag…"
        aria-label="Buscar tag"
        className="max-md:h-12 max-md:px-5 max-md:[&_input]:text-base"
        value={busca}
        onValueChange={setBusca}
      />
      <div className="flex justify-between px-3 pt-2.5 pb-1 text-[11px] max-md:px-5 text-muted-foreground">
        <span>Tags</span>
        <span className="font-mono">{tags.length}</span>
      </div>
      <CommandList
        label="Tags"
        aria-multiselectable
        className="max-h-[310px] px-1.5 pb-1.5 max-md:max-h-none max-md:min-h-0 max-md:flex-1 max-md:px-3"
      >
        {encontradas.map(({ id, nome, cor, quantidadeDeCartoes }) => {
          const marcada = marcadas.has(id);
          return (
            <CommandItem
              key={id}
              value={id}
              aria-checked={marcada}
              className="flex h-[34px] items-center gap-2.5 rounded-md px-2 text-[13.5px] max-md:h-12 max-md:text-[15px]"
              onSelect={() => {
                const ids = selecionadas.map((tag) => tag.id);
                aoFiltrar(marcada ? ids.filter((outro) => outro !== id) : [...ids, id]);
              }}
            >
              <CaixaMarcada marcada={marcada} />
              <PontoDaTag cor={cor} className="size-[7px]" />
              <span className="flex-1 truncate">{nome}</span>
              <span className="font-mono text-[11px] text-muted-foreground">{quantidadeDeCartoes}</span>
            </CommandItem>
          );
        })}
        {encontradas.length === 0 && busca && (
          <p className="px-2 py-2 text-[13px] text-muted-foreground">Nenhuma tag com esse nome</p>
        )}
      </CommandList>
      <div className="flex items-center justify-between border-t border-border px-3 py-2 text-xs text-muted-foreground max-md:px-5 max-md:pb-[max(16px,env(safe-area-inset-bottom))] max-md:text-sm">
        <button
          type="button"
          className="rounded-xs text-foreground underline max-md:-my-2 max-md:h-11"
          onClick={aoGerenciar}
        >
          Gerenciar tags
        </button>
        <span className="flex items-center gap-1.5 max-md:hidden">
          <Kbd>↵</Kbd> marcar <Kbd>Esc</Kbd>
        </span>
      </div>
    </Command>
  );
}

function BotaoDeFiltro({ quantidade = 0, ...props }: { quantidade?: number } & React.ComponentProps<'button'>) {
  return (
    <button
      type="button"
      id={ID_DO_FILTRO}
      aria-label={quantidade > 0 ? `Filtrar por tags, ${quantidade} selecionadas` : 'Filtrar por tags'}
      className={cn(
        'relative flex shrink-0 items-center justify-center max-md:size-11 max-md:rounded-[10px]',
        'md:h-8 md:gap-2 md:rounded-lg md:border md:bg-card md:pr-2.5 md:pl-[11px] md:text-[13px] md:font-medium md:hover:bg-muted',
        quantidade > 0 ? 'border-foreground' : 'border-border',
      )}
      {...props}
    >
      <ListFilter strokeWidth={1.5} className="size-5 md:size-[15px]" aria-hidden />
      <span className="max-md:hidden">Filtrar</span>
      {quantidade > 0 ? (
        <span className="flex h-[18px] min-w-[18px] items-center justify-center rounded-[9px] bg-foreground px-[5px] font-mono text-[11px] font-normal text-background max-md:absolute max-md:top-0.5 max-md:right-0.5">
          {quantidade}
        </span>
      ) : (
        <span className="flex max-md:hidden">
          <Kbd>F</Kbd>
        </span>
      )}
    </button>
  );
}

export const FiltroIndisponivel = () => <BotaoDeFiltro disabled />;

export function FiltroDeTags({ aberto, aoAbrir, selecionadas, ...lista }: FiltroDeTagsProps) {
  const isMobile = useIsMobile();

  if (isMobile) {
    return (
      <Drawer open={aberto} onOpenChange={aoAbrir}>
        <DrawerTrigger asChild>
          <BotaoDeFiltro quantidade={selecionadas.length} />
        </DrawerTrigger>
        <DrawerContent>
          <DrawerTitle className="px-5 pt-3 pb-2 text-base font-medium">Filtrar por tags</DrawerTitle>
          <ListaDoFiltro selecionadas={selecionadas} {...lista} />
        </DrawerContent>
      </Drawer>
    );
  }
  return (
    <Popover open={aberto} onOpenChange={aoAbrir}>
      <PopoverTrigger asChild>
        <BotaoDeFiltro quantidade={selecionadas.length} />
      </PopoverTrigger>
      <PopoverContent align="start" className="w-[300px]" aria-label="Filtrar por tags">
        <ListaDoFiltro selecionadas={selecionadas} {...lista} />
      </PopoverContent>
    </Popover>
  );
}
