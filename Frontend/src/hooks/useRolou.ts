import { useSyncExternalStore } from 'react';

export const COLUNA_ROLAVEL = 'coluna-rolavel';

function observar(aoMudar: () => void) {
  document.addEventListener('scroll', aoMudar, { capture: true, passive: true });
  return () => {
    document.removeEventListener('scroll', aoMudar, { capture: true });
  };
}

const estaNaTela = (coluna: Element) => Math.abs(coluna.getBoundingClientRect().left) < coluna.clientWidth / 2;

function rolou() {
  const colunas = [...document.querySelectorAll(`[data-slot="${COLUNA_ROLAVEL}"]`)];
  return (colunas.find(estaNaTela)?.scrollTop ?? window.scrollY) > 0;
}

export const useRolou = () => useSyncExternalStore(observar, rolou);
