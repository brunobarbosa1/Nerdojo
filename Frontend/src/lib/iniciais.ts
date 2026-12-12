const primeiraLetra = (palavra = '') => Array.from(palavra)[0]?.toLocaleUpperCase('pt-BR') ?? '';

export function iniciais(nome: string) {
  const palavras = nome.trim().split(/\s+/);
  const sobrenome = palavras.length > 1 ? palavras.at(-1) : undefined;
  return primeiraLetra(palavras[0]) + primeiraLetra(sobrenome);
}
