import { Check, Plus } from 'lucide-react';
import { useState } from 'react';
import type { Tag } from '@/api/quadro';
import { Kbd } from '@/components/Kbd';
import { PontoDaTag, TagChip } from '@/components/TagChip';
import { CommandItem } from '@/components/ui/command';
import type { CorDeTag } from '@/lib/coresDeTag';
import { contarCartoes, contem } from '@/lib/texto';
import { SeletorDeCor } from './SeletorDeCor';
import { maisUsadasPrimeiro } from './sugerirTags';

export const ITEM_DE_CRIACAO = 'criar';

const recado = 'px-3 py-2.5 text-[13px] leading-normal text-muted-foreground';

interface ListaDeTagsProps {
  tags: Tag[];
  aplicadas: string[];
  texto: string;
  cor: CorDeTag;
  cheio: boolean;
  podeCriar: boolean;
  aoEscolherCor: (cor: CorDeTag) => void;
  aoCriar: () => void;
  aoAlternar: (tagId: string) => void;
}

export function ListaDeTags(props: ListaDeTagsProps) {
  const { tags, aplicadas, texto, cor, cheio, podeCriar, aoEscolherCor, aoCriar, aoAlternar } = props;
  const [ordem] = useState(() => new Map(tags.toSorted(maisUsadasPrimeiro).map(({ id }, indice) => [id, indice])));
  const lugar = ({ id }: Tag) => ordem.get(id) ?? ordem.size;
  const encontradas = tags.filter(({ nome }) => contem(nome, texto)).sort((a, b) => lugar(a) - lugar(b));

  if (tags.length === 0 && !podeCriar) {
    return <p className={recado}>Você ainda não tem tags. Digite um nome para criar a primeira.</p>;
  }

  return (
    <>
      {encontradas.length > 0 ? (
        <div className="m-1.5">
          {encontradas.map(({ id, nome, cor: corDaTag, quantidadeDeCartoes }) => {
            const aplicada = aplicadas.includes(id);
            return (
              <CommandItem
                key={id}
                value={id}
                aria-checked={aplicada}
                disabled={cheio && !aplicada}
                className="flex h-[34px] items-center gap-2.5 rounded-[7px] px-2.5 text-sm data-[disabled=true]:cursor-default data-[disabled=true]:opacity-50 max-md:h-11"
                onSelect={() => {
                  aoAlternar(id);
                }}
              >
                <PontoDaTag cor={corDaTag} className="size-[7px]" />
                <span className="truncate">{nome}</span>
                <span className="ml-auto flex items-center gap-2.5 font-mono text-[11px] whitespace-nowrap text-muted-foreground">
                  {aplicada && <Check size={14} strokeWidth={2} className="text-foreground" aria-hidden />}
                  {contarCartoes(quantidadeDeCartoes)}
                </span>
              </CommandItem>
            );
          })}
        </div>
      ) : (
        <p className={recado}>Nenhuma tag com esse nome</p>
      )}
      {podeCriar && (
        <div className="mx-1.5 mb-1.5 flex flex-col rounded-[7px] has-data-[selected=true]:bg-muted">
          <CommandItem
            value={ITEM_DE_CRIACAO}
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
      )}
    </>
  );
}
