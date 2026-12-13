import { Tooltip as TooltipPrimitive } from 'radix-ui';
import { useState } from 'react';

interface TooltipButtonProps extends React.ComponentProps<'button'> {
  tooltip: React.ReactNode;
  distancia?: number | undefined;
}

function TooltipButton({ tooltip, distancia = 6, ...props }: TooltipButtonProps) {
  const [aberto, setAberto] = useState(false);

  return (
    <TooltipPrimitive.Provider delayDuration={0}>
      <TooltipPrimitive.Root open={aberto} onOpenChange={setAberto}>
        <TooltipPrimitive.Trigger
          type="button"
          data-slot="tooltip-button"
          onPointerDown={(evento) => {
            evento.preventDefault();
          }}
          onClick={(evento) => {
            evento.preventDefault();
            evento.currentTarget.focus();
            setAberto(true);
          }}
          {...props}
        />
        <TooltipPrimitive.Portal>
          <TooltipPrimitive.Content
            data-slot="tooltip-content"
            sideOffset={distancia}
            collisionPadding={16}
            className="z-50 rounded-lg border border-border bg-popover px-2.5 py-1.5 text-xs text-popover-foreground shadow-floating presenca scale-100 transition-[scale,opacity] [--duracao:var(--duracao-padrao)] origin-(--radix-tooltip-content-transform-origin) data-closed:scale-96 data-closed:opacity-0 starting:scale-96 starting:opacity-0"
          >
            {tooltip}
          </TooltipPrimitive.Content>
        </TooltipPrimitive.Portal>
      </TooltipPrimitive.Root>
    </TooltipPrimitive.Provider>
  );
}

export { TooltipButton };
