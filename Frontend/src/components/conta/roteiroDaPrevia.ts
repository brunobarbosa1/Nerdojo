import type { CorDeTag } from '@/lib/coresDeTag';

export interface CartaoDaPrevia {
  titulo: string;
  tag: string;
  cor: CorDeTag;
}

export interface Peca {
  chave: string;
  cartao?: CartaoDaPrevia | undefined;
  carregado?: boolean;
  dominado?: boolean;
  saindo?: boolean;
}

const EM_VIAGEM: CartaoDaPrevia[] = [
  { titulo: 'Verbos irregulares', tag: 'Inglês', cor: 'azul' },
  { titulo: 'Acordes com pestana', tag: 'Violão', cor: 'laranja' },
  { titulo: 'Crase sem medo', tag: 'Português', cor: 'ambar' },
  { titulo: 'Fotografia no modo manual', tag: 'Fotografia', cor: 'ciano' },
  { titulo: 'Inglês para viagem', tag: 'Inglês', cor: 'azul' },
  { titulo: 'Juros compostos', tag: 'Finanças', cor: 'verde' },
  { titulo: 'Docker Compose', tag: 'Programação', cor: 'violeta' },
];

const SEMPRE_EM_ESTUDO: CartaoDaPrevia[] = [
  { titulo: 'Anatomia do coração', tag: 'Medicina', cor: 'vermelho' },
  { titulo: 'Treino de corrida 5 km', tag: 'Corrida', cor: 'rosa' },
  { titulo: 'Escalas maiores', tag: 'Violão', cor: 'laranja' },
];

const SEMPRE_DOMINADO: CartaoDaPrevia = { titulo: 'Reserva de emergência', tag: 'Finanças', cor: 'verde' };

const DURACAO_DAS_CENAS = [1400, 1100, 1200, 1100, 2400];

export const CENA = { naFila: 0, indoEstudar: 1, estudando: 2, indoDominar: 3, dominado: 4 };

export const cenaDo = (passo: number) => passo % DURACAO_DAS_CENAS.length;

export const duracaoDo = (passo: number) => DURACAO_DAS_CENAS[cenaDo(passo)];

const VAGA: Peca = { chave: 'vaga' };

const emViagem = (ordem: number, extras?: Partial<Peca>): Peca => ({
  chave: `viagem-${ordem}`,
  cartao: EM_VIAGEM.at(ordem % EM_VIAGEM.length),
  ...extras,
});

const fixa = (cartao: CartaoDaPrevia, extras?: Partial<Peca>): Peca => ({ chave: cartao.titulo, cartao, ...extras });

export function montarPrevia(passo: number) {
  const cena = cenaDo(passo);
  const volta = Math.floor(passo / DURACAO_DAS_CENAS.length);
  const fila = [1, 2, 3].map((distancia) => emViagem(volta + distancia));
  const anteriores = [1, 2].map((distancia) => emViagem(volta - distancia, { dominado: true }));
  const dominados = 12 + volta + (cena === CENA.dominado ? 1 : 0);

  return {
    dominados,
    total: dominados + 18,
    destino: { [CENA.indoEstudar]: 'Estudando', [CENA.indoDominar]: 'Dominei' }[cena],
    aprender: {
      quantidade: cena === CENA.indoEstudar ? 10 : 11,
      pecas: {
        [CENA.naFila]: [emViagem(volta), ...fila],
        [CENA.indoEstudar]: [VAGA, ...fila],
      }[cena] ?? [...fila, emViagem(volta + 4)],
    },
    estudando: {
      quantidade: cena === CENA.estudando ? 8 : 7,
      pecas: [
        ...({
          [CENA.indoEstudar]: [emViagem(volta, { carregado: true })],
          [CENA.estudando]: [emViagem(volta)],
          [CENA.indoDominar]: [VAGA],
        }[cena] ?? []),
        ...SEMPRE_EM_ESTUDO.map((cartao) => fixa(cartao)),
      ],
    },
    dominei: {
      quantidade: dominados,
      pecas: [
        fixa(SEMPRE_DOMINADO, { dominado: true }),
        ...({
          [CENA.indoDominar]: [emViagem(volta, { carregado: true })],
          [CENA.dominado]: [emViagem(volta, { dominado: true })],
        }[cena] ?? []),
        ...anteriores,
        ...(cena === CENA.naFila && volta > 0 ? [emViagem(volta - 3, { dominado: true, saindo: true })] : []),
      ],
    },
  };
}
