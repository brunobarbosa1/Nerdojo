import { useDndContext } from '@dnd-kit/core';

export function IndicadorDeQueda() {
  const { activeNodeRect } = useDndContext();

  return (
    <li aria-hidden className="relative" style={{ height: activeNodeRect?.height }}>
      <div className="absolute inset-x-0 -top-1.5 h-0.5 rounded-xs bg-foreground" />
    </li>
  );
}
