import { useEffect, useState, useSyncExternalStore } from 'react';
import { CENA, duracaoDo } from './roteiroDaPrevia';

const podeAnimar = window.matchMedia('(min-width: 1080px) and (prefers-reduced-motion: no-preference)');

function observar(aoMudar: () => void) {
  podeAnimar.addEventListener('change', aoMudar);
  return () => {
    podeAnimar.removeEventListener('change', aoMudar);
  };
}

export function usePassoDaPrevia() {
  const animado = useSyncExternalStore(observar, () => podeAnimar.matches);
  const [passo, setPasso] = useState(0);

  useEffect(() => {
    if (!animado) {
      return;
    }
    const espera = setTimeout(() => {
      setPasso(passo + 1);
    }, duracaoDo(passo));
    return () => {
      clearTimeout(espera);
    };
  }, [animado, passo]);

  return animado ? passo : CENA.indoDominar;
}
