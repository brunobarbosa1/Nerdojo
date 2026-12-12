interface DicaDeTecladoProps {
  coluna: string;
  posicao: number;
  total: number;
}

export function DicaDeTeclado({ coluna, posicao, total }: DicaDeTecladoProps) {
  return (
    <div
      aria-hidden
      className="fixed bottom-16 left-1/2 z-40 flex -translate-x-1/2 items-center gap-2.5 rounded-[10px] bg-foreground px-3.5 py-2.5 text-[13px] whitespace-nowrap text-background shadow-pill"
    >
      <span>
        Movendo para <strong className="font-semibold">{coluna}</strong>, posição {posicao} de {total}
      </span>
      <span className="opacity-40">·</span>
      <span className="opacity-75">←→ coluna · ↑↓ posição · Espaço solta · Esc cancela</span>
    </div>
  );
}
