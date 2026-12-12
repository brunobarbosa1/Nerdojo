import { Plus } from 'lucide-react';
import type { Tag } from '@/api/quadro';
import { Kbd } from '@/components/Kbd';
import { PontoDaTag, TagChip } from '@/components/TagChip';
import { CommandItem } from '@/components/ui/command';
import type { CorDeTag } from '@/lib/coresDeTag';
import { contarCartoes } from '@/lib/texto';
import { SeletorDeCor } from './SeletorDeCor';

const cabecalho = 'px-3 pt-2.5 pb-1 text-[11px] text-muted-foreground';

interface SugestoesDeTagProps {
  texto: string;
  podeCriar: boolean;
  parecidas: Tag[];
  cor: CorDeTag;
  aoEscolherCor: (cor: CorDeTag) => void;
  aoCriar: () => void;
  aoAplicar: (tag: Tag) => void;
}

export function SugestoesDeTag(props: SugestoesDeTagProps) {
  const { texto, podeCriar, parecidas, cor, aoEscolherCor, aoCriar, aoAplicar } = props;

  return (
    <>
      {podeCriar && (
        <>
          <p className={cabecalho}>Nenhuma tag com esse nome</p>
          <div className="mx-1.5 flex flex-col rounded-[7px] bg-muted">
            <CommandItem
              value="criar"
              className="flex items-center gap-2.5 rounded-[7px] p-2.5 text-sm"
              onSelect={aoCriar}
            >
              <Plus size={15} strokeWidth={1.5} className="shrink-0" aria-hidden />
              <span className="shrink-0">Criar tag</span>
              <TagChip nome={texto.trim()} cor={cor} className="h-6 px-[9px] text-[12.5px]" />
              <span className="ml-auto flex max-md:hidden">
                <Kbd>↵</Kbd>
              </span>
            </CommandItem>
            <div className="flex items-center gap-2 pt-0.5 pr-2.5 pb-2.5 pl-[35px] max-md:px-2">
              <SeletorDeCor rotulo="Cor da nova tag" cor={cor} foraDoTab aoEscolher={aoEscolherCor} />
              <span className="ml-auto font-mono text-[11px] text-muted-foreground max-md:hidden">Tab troca a cor</span>
            </div>
          </div>
        </>
      )}
      {parecidas.length > 0 && (
        <>
          {podeCriar && <p className={cabecalho}>Parecidas</p>}
          <div className={podeCriar ? 'mx-1.5 mb-1.5' : 'm-1.5'}>
            {parecidas.map((tag) => (
              <CommandItem
                key={tag.id}
                value={tag.id}
                className="flex h-[34px] items-center gap-2.5 rounded-[7px] px-2.5 text-sm max-md:h-11"
                onSelect={() => {
                  aoAplicar(tag);
                }}
              >
                <PontoDaTag cor={tag.cor} className="size-[7px]" />
                <span className="truncate">{tag.nome}</span>
                <span className="ml-auto font-mono text-[11px] whitespace-nowrap text-muted-foreground">
                  {contarCartoes(tag.quantidadeDeCartoes)}
                </span>
              </CommandItem>
            ))}
          </div>
        </>
      )}
      {podeCriar && parecidas.length === 0 && <div className="h-1.5" />}
    </>
  );
}
