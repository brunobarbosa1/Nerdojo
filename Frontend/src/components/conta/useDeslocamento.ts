import { useLayoutEffect, useRef } from 'react';

const MOVIMENTO = { duration: 750, easing: 'cubic-bezier(0.65, 0, 0.2, 1)' };

export function useDeslocamento(passo: number) {
  const area = useRef<HTMLDivElement>(null);
  const lugares = useRef(new Map<string, { x: number; y: number }>());

  useLayoutEffect(() => {
    if (!area.current) {
      return;
    }
    const base = area.current.getBoundingClientRect();
    const novos = new Map<string, { x: number; y: number }>();
    for (const peca of area.current.querySelectorAll<HTMLElement>('[data-peca]')) {
      const chave = peca.dataset.peca ?? '';
      const { x, y } = peca.getBoundingClientRect();
      const lugar = { x: x - base.x, y: y - base.y };
      const anterior = lugares.current.get(chave);
      novos.set(chave, lugar);
      if (anterior && (anterior.x !== lugar.x || anterior.y !== lugar.y)) {
        const origem = `translate(${anterior.x - lugar.x}px, ${anterior.y - lugar.y}px)`;
        peca.animate([{ transform: origem }, { transform: 'none' }], MOVIMENTO);
      }
    }
    lugares.current = novos;
  }, [passo]);

  return area;
}
