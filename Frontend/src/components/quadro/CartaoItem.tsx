import { useSortable } from '@dnd-kit/sortable';
import { cn } from 'cn';
import { memo } from 'react';
import type { Cartao, Tag } from '@/api/quadro';
import { CheckDeDominado } from '@/components/CheckDeDominado';
import { TagChip } from '@/components/TagChip';
import { useIsMobile } from '@/hooks/useIsMobile';
import { idDoCartao } from './idsDosCampos';

const formaDoCartao =
  'flex w-full flex-col gap-2 rounded-[10px] border px-4 py-3.5 text-left text-foreground md:rounded-lg';

export const ConteudoDoCartao = memo(function ConteudoDoCartao({ cartao, tags }: { cartao: Cartao; tags: Tag[] }) {
  const tamanhoDoChip = useIsMobile() ? 'grande' : 'normal';
  const dominado = cartao.coluna === 'Dominei';

  return (
    <>
      <span className="flex items-start gap-2">
        {dominado && (
          <span className="mt-0.5 flex">
            <CheckDeDominado />
          </span>
        )}
        <span
          className={cn(
            'min-w-0 text-[15px] leading-[1.4] tracking-[-0.01em] wrap-anywhere md:text-sm',
            dominado ? 'font-normal' : 'font-medium',
          )}
        >
          {cartao.titulo}
        </span>
      </span>
      {cartao.descricao && (
        <span className="line-clamp-2 text-[13.5px] leading-[1.45] wrap-anywhere text-muted-foreground md:text-[13px]">
          {cartao.descricao}
        </span>
      )}
      {tags.length > 0 && (
        <span className="flex flex-wrap gap-1.5 md:mt-0.5">
          {tags.map((tag) => (
            <TagChip key={tag.id} nome={tag.nome} cor={tag.cor} tamanho={tamanhoDoChip} />
          ))}
        </span>
      )}
    </>
  );
});

interface CartaoItemProps {
  cartao: Cartao;
  tags: Tag[];
  aoAbrir: (cartaoId: string) => void;
}

export function CartaoItem({ cartao, tags, aoAbrir }: CartaoItemProps) {
  const { attributes, listeners, setNodeRef, isDragging } = useSortable({
    id: cartao.id,
    data: { coluna: cartao.coluna, cartao },
    attributes: { roleDescription: 'cartão que pode ser movido' },
  });

  return (
    <button
      ref={setNodeRef}
      id={idDoCartao(cartao.id)}
      data-peca={cartao.id}
      type="button"
      className={cn(
        formaDoCartao,
        'relative touch-manipulation select-none',
        isDragging
          ? 'border-dashed border-border-strong scale-100 outline-none *:invisible'
          : 'cursor-grab! border-border bg-card hover:border-border-strong',
      )}
      onClick={() => {
        aoAbrir(cartao.id);
      }}
      onKeyUp={(evento) => {
        if (evento.code === 'Space') {
          evento.preventDefault();
        }
      }}
      {...attributes}
      {...listeners}
    >
      <ConteudoDoCartao cartao={cartao} tags={tags} />
    </button>
  );
}

export function CartaoArrastado({ cartao, tags }: Omit<CartaoItemProps, 'aoAbrir'>) {
  return (
    <div
      data-slot="cartao-arrastado"
      className={cn(
        formaDoCartao,
        'cursor-grabbing border-border-strong bg-card shadow-dragging rotate-(--inclinacao-do-arrasto)',
      )}
    >
      <ConteudoDoCartao cartao={cartao} tags={tags} />
    </div>
  );
}
