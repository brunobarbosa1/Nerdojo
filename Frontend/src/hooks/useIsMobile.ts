import { useSyncExternalStore } from 'react';

const consulta = window.matchMedia('(max-width: 767px)');

function observar(aoMudar: () => void) {
  consulta.addEventListener('change', aoMudar);
  return () => {
    consulta.removeEventListener('change', aoMudar);
  };
}

export const useIsMobile = () => useSyncExternalStore(observar, () => consulta.matches);
