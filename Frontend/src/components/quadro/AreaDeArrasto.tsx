import {
  DndContext,
  DragOverlay,
  KeyboardSensor,
  MouseSensor,
  TouchSensor,
  useSensor,
  useSensors,
  type Announcements,
  type DragStartEvent,
  type KeyboardCoordinateGetter,
} from '@dnd-kit/core';
import { useEffect, useMemo, useRef, useState } from 'react';
import { moverCartao } from '@/api/cartoes';
import type { Cartao, CartoesPorColuna } from '@/api/quadro';
import { rotuloDaColuna } from '@/lib/colunas';
import { MOVIMENTO_LIVRE } from '@/lib/movimento';
import { CartaoArrastado } from './CartaoItem';
import { useQuadro } from './contexto';
import { useContinuidade } from './useContinuidade';
import { DicaDeTeclado } from './DicaDeTeclado';
import { focarCartao } from './idsDosCampos';
import {
  coordenadasDoLugar,
  detectarDestino,
  lugarDaColisao,
  mesmoLugar,
  proximoLugar,
  semLugarRepetido,
  type Lugar,
} from './lugarDeDestino';

export interface Arrasto {
  cartao: Cartao;
  origem: Lugar;
  destino: Lugar;
  porTeclado: boolean;
  porToque: boolean;
}

const TECLAS = { start: ['Space'], cancel: ['Escape'], end: ['Space', 'Enter', 'Tab'] };
const SETAS = ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'];
const INSTRUCOES = 'Para mover o cartão, aperte Espaço, use as setas e aperte Espaço de novo. Esc cancela.';
const SEM_ATUALIZAR_PUXANDO = 'overscroll-y-contain';
const DESVIO_DO_TECLADO = { x: 8, y: 6 };

const movimentoLivre = window.matchMedia(MOVIMENTO_LIVRE);

function medirSemPressao(elemento: HTMLElement) {
  const { x, y, width, height } = elemento.getBoundingClientRect();
  const escala = Number.parseFloat(getComputedStyle(elemento).scale) || 1;
  const largura = width / escala;
  const altura = height / escala;
  return new DOMRect(x - (largura - width) / 2, y - (altura - height) / 2, largura, altura);
}

interface AreaDeArrastoProps {
  visiveis: CartoesPorColuna;
  somenteNaColuna: boolean;
  escalonar: boolean;
  coberto: boolean;
  children: (arrasto: Arrasto | null, observarArea: React.RefCallback<HTMLElement>) => React.ReactNode;
}

export function AreaDeArrasto(props: AreaDeArrastoProps) {
  const { visiveis, somenteNaColuna, escalonar, coberto, children } = props;
  const { alterar, tagsDoCartao } = useQuadro();
  const [arrasto, setArrasto] = useState<Arrasto | null>(null);
  const emCurso = useRef<Arrasto | null>(null);
  const anunciado = useRef<Lugar | null>(null);
  const { observarArea, soltarDe } = useContinuidade({ escalonar, coberto });

  const porToque = arrasto?.porToque ?? false;

  useEffect(() => {
    document.documentElement.classList.toggle(SEM_ATUALIZAR_PUXANDO, porToque);
    return () => {
      document.documentElement.classList.remove(SEM_ATUALIZAR_PUXANDO);
    };
  }, [porToque]);

  const atualizar = (novo: Arrasto) => {
    emCurso.current = novo;
    setArrasto(novo);
  };

  const coordinateGetter: KeyboardCoordinateGetter = (evento, { context }) => {
    const atual = emCurso.current;
    if (!atual || !SETAS.includes(evento.code)) {
      return undefined;
    }
    evento.preventDefault();
    const medidas = { recipientes: context.droppableContainers.getEnabled(), retangulos: context.droppableRects };
    const lugar = proximoLugar(evento.code, atual.destino, atual.origem, medidas);
    if (!lugar || (somenteNaColuna && lugar.coluna !== atual.origem.coluna)) {
      return undefined;
    }
    const coordenadas = coordenadasDoLugar(lugar, medidas);
    return coordenadas && { x: coordenadas.x + DESVIO_DO_TECLADO.x, y: coordenadas.y + DESVIO_DO_TECLADO.y };
  };

  const sensors = useSensors(
    useSensor(MouseSensor, { activationConstraint: { distance: 6 } }),
    useSensor(TouchSensor, { activationConstraint: { delay: 200, tolerance: 5 } }),
    useSensor(KeyboardSensor, {
      coordinateGetter,
      keyboardCodes: TECLAS,
      scrollBehavior: movimentoLivre.matches ? 'smooth' : 'auto',
    }),
  );

  const aoPegar = ({ active, activatorEvent }: DragStartEvent) => {
    const cartao = active.data.current?.cartao as Cartao;
    const origem = { coluna: cartao.coluna, indice: visiveis[cartao.coluna].findIndex(({ id }) => id === cartao.id) };
    anunciado.current = origem;
    atualizar({
      cartao,
      origem,
      destino: origem,
      porTeclado: activatorEvent instanceof KeyboardEvent,
      porToque: 'touches' in activatorEvent,
    });
  };

  const aoMover = (lugar: Lugar | undefined) => {
    const atual = emCurso.current;
    if (!atual || !lugar) {
      return;
    }
    const destino = semLugarRepetido(lugar, atual.origem);
    if (!mesmoLugar(destino, atual.destino)) {
      atualizar({ ...atual, destino });
    }
  };

  const largar = () => {
    if (emCurso.current) {
      soltarDe(emCurso.current.cartao.id, document.querySelector('[data-slot="cartao-arrastado"]'));
    }
    setArrasto(null);
  };

  const aoSoltar = () => {
    const atual = emCurso.current;
    largar();
    if (!atual || mesmoLugar(atual.destino, atual.origem)) {
      return;
    }
    const { coluna, indice } = atual.destino;
    const vizinhos = visiveis[coluna];
    alterar(
      moverCartao(atual.cartao.id, {
        coluna,
        depoisDe: vizinhos[indice - 1]?.id ?? null,
        antesDe: vizinhos[indice]?.id ?? null,
      }),
    );
    if (atual.porTeclado) {
      requestAnimationFrame(() => {
        focarCartao(atual.cartao.id);
      });
    }
  };

  const posicaoNaColuna = ({ origem, destino }: Arrasto) => {
    const mesmaColuna = destino.coluna === origem.coluna;
    return {
      posicao: destino.indice + (mesmaColuna && destino.indice > origem.indice ? 0 : 1),
      total: visiveis[destino.coluna].length + (mesmaColuna ? 0 : 1),
    };
  };

  const announcements: Announcements = {
    onDragStart: ({ active }) =>
      `Cartão ${(active.data.current?.cartao as Cartao).titulo} pego. Use as setas para mover e Espaço para soltar.`,
    onDragMove: () => {
      const atual = emCurso.current;
      if (!atual || (anunciado.current && mesmoLugar(atual.destino, anunciado.current))) {
        return undefined;
      }
      anunciado.current = atual.destino;
      const { posicao, total } = posicaoNaColuna(atual);
      return `${atual.cartao.titulo} em ${rotuloDaColuna(atual.destino.coluna)}, posição ${posicao} de ${total}.`;
    },
    onDragOver: () => undefined,
    onDragEnd: () => {
      const atual = emCurso.current;
      return atual
        ? `${atual.cartao.titulo} solto em ${rotuloDaColuna(atual.destino.coluna)}, posição ${posicaoNaColuna(atual).posicao}.`
        : undefined;
    },
    onDragCancel: ({ active }) => {
      const cartao = active.data.current?.cartao as Cartao;
      return `Movimento cancelado. ${cartao.titulo} voltou para ${rotuloDaColuna(cartao.coluna)}.`;
    },
  };

  const collisionDetection = useMemo(() => detectarDestino(somenteNaColuna), [somenteNaColuna]);

  return (
    <DndContext
      sensors={sensors}
      collisionDetection={collisionDetection}
      measuring={{ draggable: { measure: medirSemPressao } }}
      autoScroll={{ threshold: { x: 0, y: somenteNaColuna ? 0.3 : 0.25 } }}
      accessibility={{ announcements, screenReaderInstructions: { draggable: INSTRUCOES } }}
      onDragStart={aoPegar}
      onDragMove={({ collisions }) => {
        aoMover(lugarDaColisao(collisions));
      }}
      onDragEnd={aoSoltar}
      onDragCancel={largar}
    >
      {children(arrasto, observarArea)}
      <DragOverlay dropAnimation={null}>
        {arrasto && <CartaoArrastado cartao={arrasto.cartao} tags={tagsDoCartao(arrasto.cartao)} />}
      </DragOverlay>
      {arrasto?.porTeclado && (
        <DicaDeTeclado coluna={rotuloDaColuna(arrasto.destino.coluna)} {...posicaoNaColuna(arrasto)} />
      )}
    </DndContext>
  );
}
