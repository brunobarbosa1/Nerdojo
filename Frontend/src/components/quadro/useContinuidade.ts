import { useCallback, useLayoutEffect, useRef } from 'react';
import { animar, duracaoDe, intervaloDaEntrada } from '@/lib/movimento';

const CARTOES_COM_INTERVALO = 8;
const MENOR_DESLOCAMENTO = 1;
const PARTE_VISIVEL = 0.6;

interface Ponto {
  x: number;
  y: number;
}

interface Medida extends Ponto {
  corpo: HTMLElement;
}

interface Deslocamento extends Ponto {
  animacao: Animation;
  solto: boolean;
}

interface Continuidade {
  escalonar: boolean;
  coberto: boolean;
}

const caixaDe = (peca: HTMLElement) => peca.closest('li') ?? peca;

function origemDe(corpo: HTMLElement): Ponto {
  const { left, top } = corpo.getBoundingClientRect();
  return { x: left - corpo.scrollLeft, y: top - corpo.scrollTop };
}

function medir(area: HTMLElement) {
  const medidas = new Map<HTMLElement, Medida>();
  for (const peca of area.querySelectorAll<HTMLElement>('[data-peca]')) {
    const caixa = caixaDe(peca);
    if (caixa.offsetParent instanceof HTMLElement) {
      medidas.set(peca, { corpo: caixa.offsetParent, x: caixa.offsetLeft, y: caixa.offsetTop });
    }
  }
  return medidas;
}

const chaveDe = (peca: HTMLElement) => peca.dataset.peca ?? '';

const porChave = (medidas: Map<HTMLElement, Medida>) =>
  new Map([...medidas].map(([peca, medida]) => [chaveDe(peca), medida]));

function restanteDe({ animacao }: Deslocamento) {
  return 1 - (animacao.effect?.getComputedTiming().progress ?? 1);
}

function entrarEmSequencia(medidas: Map<HTMLElement, Medida>) {
  const intervalo = intervaloDaEntrada();
  const ordemNoCorpo = new Map<HTMLElement, number>();
  for (const [peca, { corpo }] of medidas) {
    const caixa = peca.closest('li');
    if (caixa) {
      const ordem = ordemNoCorpo.get(corpo) ?? 0;
      ordemNoCorpo.set(corpo, ordem + 1);
      animar(
        caixa,
        [
          { opacity: 0, transform: 'translateY(4px)' },
          { opacity: 1, transform: 'none' },
        ],
        {
          duracao: 'padrao',
          curva: 'entrada',
          espera: Math.min(ordem, CARTOES_COM_INTERVALO) * intervalo,
        },
      );
    }
  }
}

function deslizar(peca: HTMLElement, { x, y }: Ponto, restoDaQueda: number, porCima: boolean) {
  const queda = restoDaQueda > 0 && {
    transform: `translate(${x}px, ${y}px) rotate(calc(var(--inclinacao-do-arrasto) * ${restoDaQueda}))`,
    boxShadow: 'var(--elevation-dragging)',
  };
  const camada = porCima && { zIndex: 1 };
  return animar(
    peca,
    [
      { transform: `translate(${x}px, ${y}px)`, ...queda, ...camada },
      { transform: 'none', ...camada },
    ],
    { duracao: 'padrao', curva: 'padrao' },
  );
}

function desenhoDoCheck(peca: HTMLElement) {
  const traco = peca.querySelector<SVGPathElement>('[data-slot="check-de-dominado"] path');
  if (!traco) {
    return null;
  }
  const comprimento = traco.getTotalLength();
  const strokeDasharray = `${comprimento} ${comprimento * 2}`;
  const desenho = animar(
    traco,
    [
      { strokeDasharray, strokeDashoffset: comprimento * 1.2 },
      { strokeDasharray, strokeDashoffset: 0 },
    ],
    { duracao: 'painel', curva: 'padrao', espera: duracaoDe('padrao') },
  );
  desenho.pause();
  return desenho;
}

function quandoVisivel(peca: HTMLElement, agir: () => void) {
  const observador = new IntersectionObserver(
    ([entrada]) => {
      if (entrada?.isIntersecting) {
        observador.disconnect();
        agir();
      }
    },
    { threshold: PARTE_VISIVEL },
  );
  observador.observe(peca);
}

function subirContador() {
  const contador = document.querySelector('[data-contador="Dominei"]');
  if (contador) {
    animar(
      contador,
      [
        { opacity: 0, transform: 'translateY(60%)' },
        { opacity: 1, transform: 'none' },
      ],
      {
        duracao: 'painel',
        curva: 'entrada',
      },
    );
  }
}

export function useContinuidade({ escalonar, coberto }: Continuidade) {
  const area = useRef<HTMLElement | null>(null);
  const medidas = useRef<Map<string, Medida> | null>(null);
  const largura = useRef(0);
  const emCurso = useRef(new Map<string, Deslocamento>());
  const queda = useRef<{ chave: string; centro: Ponto } | null>(null);
  const desenhos = useRef(new Map<string, { peca: HTMLElement; desenho: Animation }>());

  const observarArea = useCallback((elemento: HTMLElement | null) => {
    area.current = elemento;
    if (!elemento) {
      return undefined;
    }
    const observador = new ResizeObserver(() => {
      medidas.current = porChave(medir(elemento));
      largura.current = elemento.clientWidth;
    });
    observador.observe(elemento);
    return () => {
      observador.disconnect();
      area.current = null;
      medidas.current = new Map();
    };
  }, []);

  useLayoutEffect(() => {
    if (!area.current) {
      return;
    }
    const novas = medir(area.current);
    const anteriores = medidas.current;
    const solta = queda.current;
    const redimensionou = largura.current !== area.current.clientWidth;
    medidas.current = porChave(novas);
    queda.current = null;
    largura.current = area.current.clientWidth;

    if (!anteriores || redimensionou) {
      if (!anteriores && escalonar) {
        entrarEmSequencia(novas);
      }
      return;
    }

    for (const [peca, nova] of novas) {
      const chave = chaveDe(peca);
      const anterior = anteriores.get(chave);
      const deslocamento = emCurso.current.get(chave);
      const trocouDeCorpo = anterior !== undefined && anterior.corpo !== nova.corpo;
      let partida: Ponto | undefined;
      let restoDaQueda = 0;

      if (solta?.chave === chave) {
        const origem = origemDe(nova.corpo);
        partida = {
          x: solta.centro.x - peca.offsetWidth / 2 - origem.x - nova.x,
          y: solta.centro.y - peca.offsetHeight / 2 - origem.y - nova.y,
        };
        restoDaQueda = 1;
      } else if (anterior) {
        const de = trocouDeCorpo ? origemDe(anterior.corpo) : { x: 0, y: 0 };
        const para = trocouDeCorpo ? origemDe(nova.corpo) : { x: 0, y: 0 };
        const mudanca = { x: de.x + anterior.x - para.x - nova.x, y: de.y + anterior.y - para.y - nova.y };
        if (Math.hypot(mudanca.x, mudanca.y) >= MENOR_DESLOCAMENTO) {
          const resto = deslocamento ? restanteDe(deslocamento) : 0;
          partida = {
            x: mudanca.x + (deslocamento?.x ?? 0) * resto,
            y: mudanca.y + (deslocamento?.y ?? 0) * resto,
          };
          restoDaQueda = deslocamento?.solto ? resto : 0;
        }
      }

      if (partida) {
        deslocamento?.animacao.cancel();
        const animacao = deslizar(peca, partida, restoDaQueda, trocouDeCorpo || restoDaQueda > 0);
        emCurso.current.set(chave, { ...partida, animacao, solto: restoDaQueda > 0 });
      }
      if (trocouDeCorpo) {
        const desenho = desenhoDoCheck(peca);
        desenhos.current.delete(chave);
        if (desenho) {
          desenhos.current.set(chave, { peca, desenho });
        }
      }
    }

    if (!coberto && desenhos.current.size > 0) {
      subirContador();
      desenhos.current.forEach(({ peca, desenho }) => {
        quandoVisivel(peca, () => {
          desenho.play();
        });
      });
      desenhos.current.clear();
    }
  });

  const soltarDe = useCallback((chave: string, elemento: Element | null) => {
    if (elemento) {
      const { left, top, width, height } = elemento.getBoundingClientRect();
      queda.current = { chave, centro: { x: left + width / 2, y: top + height / 2 } };
    }
  }, []);

  return { observarArea, soltarDe };
}
