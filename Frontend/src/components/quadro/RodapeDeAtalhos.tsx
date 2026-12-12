import { Kbd } from '@/components/Kbd';

const ATALHOS = [
  { tecla: 'N', acao: 'Novo cartão' },
  { tecla: 'F', acao: 'Filtrar' },
  { tecla: '?', acao: 'Atalhos' },
];

export function RodapeDeAtalhos() {
  return (
    <footer className="flex flex-wrap items-center justify-between gap-3 border-t border-border px-8 py-3 text-xs text-muted-foreground">
      <div className="flex flex-wrap items-center gap-[18px]">
        {ATALHOS.map(({ tecla, acao }) => (
          <span key={tecla} className="flex items-center gap-1.5">
            <Kbd>{tecla}</Kbd> {acao}
          </span>
        ))}
      </div>
      <div className="flex items-center gap-1.5">
        <Kbd>Espaço</Kbd> para pegar, <Kbd>←</Kbd>
        <Kbd>→</Kbd>
        <Kbd>↑</Kbd>
        <Kbd>↓</Kbd> para mover
      </div>
    </footer>
  );
}
