import { cn } from 'cn';
import { useLayoutEffect, useRef } from 'react';
import { useRolou } from '@/hooks/useRolou';

const ALTURA_DO_TOPO = '--altura-do-topo';

export function TopoFixo({ children }: { children: React.ReactNode }) {
  const bloco = useRef<HTMLDivElement>(null);
  const rolou = useRolou();

  useLayoutEffect(() => {
    const elemento = bloco.current;
    const { style } = document.documentElement;
    if (!elemento) {
      return;
    }
    const medir = () => {
      style.setProperty(ALTURA_DO_TOPO, `${elemento.offsetHeight}px`);
    };
    const observador = new ResizeObserver(medir);
    observador.observe(elemento);
    medir();
    return () => {
      observador.disconnect();
      style.removeProperty(ALTURA_DO_TOPO);
    };
  }, []);

  return (
    <div
      ref={bloco}
      data-slot="topo-fixo"
      className={cn(
        'sticky top-0 z-30 shrink-0 border-b transition-colors md:pb-3',
        rolou ? 'border-border bg-background/85 backdrop-blur-md' : 'border-transparent bg-background',
      )}
    >
      {children}
    </div>
  );
}
