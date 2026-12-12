import {
  closestCorners,
  type Active,
  type ClientRect,
  type Collision,
  type CollisionDetection,
  type DroppableContainer,
  type UniqueIdentifier,
} from '@dnd-kit/core';
import { COLUNAS, type Coluna } from '@/lib/colunas';

export interface Lugar {
  coluna: Coluna;
  indice: number;
}

interface Medidas {
  recipientes: DroppableContainer[];
  retangulos: Map<UniqueIdentifier, ClientRect>;
}

export const ESPACO_ENTRE_CARTOES = 10;

export const mesmoLugar = (a: Lugar, b: Lugar) => a.coluna === b.coluna && a.indice === b.indice;

const colunaDe = ({ data }: DroppableContainer | Active) => data.current?.coluna as Coluna;

const ehColuna = ({ id }: DroppableContainer) => COLUNAS.some((coluna) => coluna.id === id);

const meioHorizontal = ({ left, width }: ClientRect) => left + width / 2;

const meioVertical = ({ top, height }: ClientRect) => top + height / 2;

function cartoesDaColuna({ recipientes, retangulos }: Medidas, coluna: Coluna) {
  return recipientes
    .filter((recipiente) => !ehColuna(recipiente) && colunaDe(recipiente) === coluna)
    .flatMap(({ id }) => retangulos.get(id) ?? [])
    .sort((a, b) => a.top - b.top);
}

function colunaMaisProxima({ recipientes, retangulos }: Medidas, meio: number) {
  const distancia = (recipiente: DroppableContainer) => {
    const retangulo = retangulos.get(recipiente.id);
    return retangulo ? Math.abs(meioHorizontal(retangulo) - meio) : Infinity;
  };
  return recipientes.filter(ehColuna).toSorted((a, b) => distancia(a) - distancia(b))[0];
}

export function semLugarRepetido({ coluna, indice }: Lugar, origem: Lugar): Lugar {
  const logoAbaixoDaOrigem = coluna === origem.coluna && indice === origem.indice + 1;
  return logoAbaixoDaOrigem ? origem : { coluna, indice };
}

export const detectarDestino =
  (somenteNaColunaDeOrigem: boolean): CollisionDetection =>
  (args) => {
    const medidas = { recipientes: args.droppableContainers, retangulos: args.droppableRects };
    const maisProxima = colunaMaisProxima(medidas, meioHorizontal(args.collisionRect));
    const coluna = somenteNaColunaDeOrigem || !maisProxima ? colunaDe(args.active) : colunaDe(maisProxima);
    const [colisao] = closestCorners({
      ...args,
      droppableContainers: args.droppableContainers.filter((recipiente) => colunaDe(recipiente) === coluna),
    });
    const indice = cartoesDaColuna(medidas, coluna).filter(
      (retangulo) => meioVertical(retangulo) < args.collisionRect.top,
    ).length;

    return colisao ? [{ ...colisao, data: { ...colisao.data, lugar: { coluna, indice } satisfies Lugar } }] : [];
  };

export const lugarDaColisao = (colisoes: Collision[] | null) => colisoes?.[0]?.data?.lugar as Lugar | undefined;

export function proximoLugar(tecla: string, atual: Lugar, origem: Lugar, medidas: Medidas): Lugar | null {
  const colunas = COLUNAS.map(({ id }) => id);
  const quantidadeEm = (coluna: Coluna) => cartoesDaColuna(medidas, coluna).length;

  if (tecla === 'ArrowLeft' || tecla === 'ArrowRight') {
    const vizinha = colunas[colunas.indexOf(atual.coluna) + (tecla === 'ArrowLeft' ? -1 : 1)];
    return vizinha ? { coluna: vizinha, indice: Math.min(atual.indice, quantidadeEm(vizinha)) } : null;
  }
  const passo = tecla === 'ArrowUp' ? -1 : 1;
  const vizinho = { coluna: atual.coluna, indice: atual.indice + passo };
  const pulaAOrigem = vizinho.coluna === origem.coluna && vizinho.indice === origem.indice + 1;
  const indice = pulaAOrigem ? vizinho.indice + passo : vizinho.indice;
  return indice < 0 || indice > quantidadeEm(atual.coluna) ? null : { ...vizinho, indice };
}

export function coordenadasDoLugar({ coluna, indice }: Lugar, medidas: Medidas) {
  const daColuna = medidas.retangulos.get(coluna);
  const cartoes = cartoesDaColuna(medidas, coluna);
  const noLugar = cartoes[indice];
  const ultimo = cartoes.at(-1);
  const topo = noLugar?.top ?? (ultimo && ultimo.bottom + ESPACO_ENTRE_CARTOES) ?? daColuna?.top;
  return daColuna && topo !== undefined ? { x: daColuna.left, y: topo } : undefined;
}
