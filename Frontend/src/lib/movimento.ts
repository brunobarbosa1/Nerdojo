type Duracao = 'micro' | 'padrao' | 'painel' | 'acesso';
type Curva = 'entrada' | 'saida' | 'padrao';

interface Movimento {
  duracao: Duracao;
  curva: Curva;
  espera?: number;
}

export const MOVIMENTO_LIVRE = '(prefers-reduced-motion: no-preference)';

const token = (nome: string) => getComputedStyle(document.documentElement).getPropertyValue(`--${nome}`).trim();

function emMilissegundos(nome: string) {
  const valor = token(nome);
  return Number.parseFloat(valor) * (valor.endsWith('ms') ? 1 : 1000);
}

export const duracaoDe = (duracao: Duracao) => emMilissegundos(`duracao-${duracao}`);

export const intervaloDaEntrada = () => emMilissegundos('intervalo-da-entrada');

export function animar(elemento: Element, quadros: Keyframe[], { duracao, curva, espera = 0 }: Movimento) {
  return elemento.animate(quadros, {
    duration: duracaoDe(duracao),
    easing: token(`curva-${curva}`),
    delay: espera,
    fill: 'backwards',
  });
}
