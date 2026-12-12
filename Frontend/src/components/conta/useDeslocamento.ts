import { useLayoutEffect, useRef } from 'react';
import { animar } from '@/lib/movimento';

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
        animar(peca, [{ transform: origem }, { transform: 'none' }], { duracao: 'acesso', curva: 'padrao' });
      }
    }
    lugares.current = novos;
  }, [passo]);

  return area;
}
