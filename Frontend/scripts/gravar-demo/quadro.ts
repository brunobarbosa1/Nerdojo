import type { APIRequestContext } from 'playwright';
import type { CorDeTag } from '../../src/lib/coresDeTag.ts';
import { pedir } from './conta.ts';

const TAGS = {
  Inglês: 'azul',
  Violão: 'laranja',
  Finanças: 'verde',
  Programação: 'violeta',
  Medicina: 'vermelho',
  Português: 'ambar',
  Fotografia: 'ciano',
  Corrida: 'rosa',
} satisfies Record<string, CorDeTag>;

type NomeDaTag = keyof typeof TAGS;
type IdsDasTags = Map<string, string>;

interface CartaoDeExemplo {
  titulo: string;
  descricao: string;
  tag: NomeDaTag;
  coluna: 'QueroAprender' | 'Estudando' | 'Dominei';
}

const CARTOES: CartaoDeExemplo[] = [
  {
    titulo: 'Acordes com pestana',
    descricao: 'Trocar de Dó para Fá sem olhar para a mão.',
    tag: 'Violão',
    coluna: 'QueroAprender',
  },
  {
    titulo: 'Crase sem medo',
    descricao: 'Quando usar antes de horas, lugares e pronomes.',
    tag: 'Português',
    coluna: 'QueroAprender',
  },
  {
    titulo: 'Fotografia no modo manual',
    descricao: 'Abertura, velocidade e ISO, um de cada vez.',
    tag: 'Fotografia',
    coluna: 'QueroAprender',
  },
  {
    titulo: 'Verbos irregulares',
    descricao: 'Dez por dia, cada um com uma frase.',
    tag: 'Inglês',
    coluna: 'Estudando',
  },
  {
    titulo: 'Anatomia do coração',
    descricao: 'Câmaras, válvulas e o caminho do sangue.',
    tag: 'Medicina',
    coluna: 'Estudando',
  },
  {
    titulo: 'Treino de corrida 5 km',
    descricao: 'Três treinos por semana, sem pressa no ritmo.',
    tag: 'Corrida',
    coluna: 'Estudando',
  },
  {
    titulo: 'Reserva de emergência',
    descricao: 'Seis meses de gastos, guardados aos poucos.',
    tag: 'Finanças',
    coluna: 'Dominei',
  },
  {
    titulo: 'Docker Compose',
    descricao: 'Subir vários serviços com um comando só.',
    tag: 'Programação',
    coluna: 'Dominei',
  },
];

interface QuadroDaApi {
  colunas: { cartoes: { id: string }[] }[];
}

export async function criarTags(api: APIRequestContext): Promise<IdsDasTags> {
  const ids: IdsDasTags = new Map();
  for (const [nome, cor] of Object.entries(TAGS)) {
    const resposta = await pedir(api, 'POST', 'tags', { data: { nome, cor } });
    ids.set(nome, (await resposta.json()) as string);
  }
  return ids;
}

export async function reporCartoes(api: APIRequestContext, tags: IdsDasTags) {
  const { colunas } = (await (await pedir(api, 'GET', 'quadro')).json()) as QuadroDaApi;
  for (const { id } of colunas.flatMap(({ cartoes }) => cartoes)) {
    await pedir(api, 'DELETE', `cartoes/${id}`);
  }
  for (const { tag, ...cartao } of CARTOES) {
    await pedir(api, 'POST', 'cartoes', { data: { ...cartao, tagIds: [tags.get(tag)] } });
  }
}
