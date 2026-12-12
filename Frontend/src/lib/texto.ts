export const contarCartoes = (quantidade: number) => (quantidade === 1 ? '1 cartão' : `${quantidade} cartões`);

export const emUmaLinha = (texto: string) => texto.replace(/\s*[\r\n]+\s*/g, ' ');

const semAcentos = (texto: string) =>
  texto
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLowerCase();

export const contem = (texto: string, trecho: string) => semAcentos(texto).includes(semAcentos(trecho.trim()));

export const mesmoNome = (a: string, b: string) => a.trim().toLowerCase() === b.trim().toLowerCase();

export const mesmaInicial = (a: string, b: string) => semAcentos(a.trim())[0] === semAcentos(b.trim())[0];
