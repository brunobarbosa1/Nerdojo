import { useDroppable } from '@dnd-kit/core';
import { SortableContext } from '@dnd-kit/sortable';
import { Fragment } from 'react';
import type { Cartao } from '@/api/quadro';
import type { Coluna } from '@/lib/colunas';
import type { Arrasto } from './AreaDeArrasto';
import { CartaoItem } from './CartaoItem';
import { ColunaVazia } from './ColunaVazia';
import { useQuadro } from './contexto';
import { IndicadorDeQueda } from './IndicadorDeQueda';
import { mesmoLugar } from './lugarDeDestino';

const semDeslocamento = () => null;

interface ListaDeCartoesProps {
  coluna: Coluna;
  cartoes: Cartao[];
  vazia: boolean;
  arrasto: Arrasto | null;
  aoAbrir: (cartaoId: string) => void;
}

export function ListaDeCartoes({ coluna, cartoes, vazia, arrasto, aoAbrir }: ListaDeCartoesProps) {
  const { tagsDoCartao } = useQuadro();
  const { setNodeRef } = useDroppable({
    id: coluna,
    data: { coluna },
    resizeObserverConfig: { disabled: true },
  });
  const indiceDaQueda =
    arrasto?.destino.coluna === coluna && !mesmoLugar(arrasto.destino, arrasto.origem) ? arrasto.destino.indice : -1;
  const queda = <IndicadorDeQueda />;

  return (
    <SortableContext id={coluna} items={cartoes} strategy={semDeslocamento}>
      <ol ref={setNodeRef} className="flex flex-col gap-2.5 empty:-mb-2.5">
        {cartoes.map((cartao, indice) => (
          <Fragment key={cartao.id}>
            {indice === indiceDaQueda && queda}
            <li>
              <CartaoItem cartao={cartao} tags={tagsDoCartao(cartao)} aoAbrir={aoAbrir} />
            </li>
          </Fragment>
        ))}
        {indiceDaQueda === cartoes.length && queda}
        {vazia && indiceDaQueda < 0 && (
          <li>
            <ColunaVazia coluna={coluna} />
          </li>
        )}
      </ol>
    </SortableContext>
  );
}
