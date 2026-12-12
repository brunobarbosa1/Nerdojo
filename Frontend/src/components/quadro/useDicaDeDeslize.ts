import { useEffect, useState } from 'react';

const CHAVE = 'visitas-no-celular';
const VISITAS_COM_DICA = 3;

function visitasAnteriores() {
  try {
    return Number(localStorage.getItem(CHAVE)) || 0;
  } catch {
    return VISITAS_COM_DICA;
  }
}

export function useDicaDeDeslize() {
  const [visitas] = useState(visitasAnteriores);

  useEffect(() => {
    if (visitas < VISITAS_COM_DICA) {
      localStorage.setItem(CHAVE, String(visitas + 1));
    }
  }, [visitas]);

  return visitas < VISITAS_COM_DICA;
}
