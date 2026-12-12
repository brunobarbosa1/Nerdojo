import { cn } from 'cn';
import { Button } from '@/components/ui/button';
import { rotuloDaColuna, type Coluna } from '@/lib/colunas';
import { idDoAtalho } from './idsDosCampos';

interface AtalhoSoOTituloProps {
  coluna: Coluna;
  className?: string;
  aoCompor: (coluna: Coluna) => void;
}

export function AtalhoSoOTitulo({ coluna, className, aoCompor }: AtalhoSoOTituloProps) {
  return (
    <Button
      id={idDoAtalho(coluna)}
      variant="ghost"
      aria-label={`Só o título: novo cartão em ${rotuloDaColuna(coluna)}`}
      className={cn('h-9 px-2.5 font-normal', className)}
      onClick={() => {
        aoCompor(coluna);
      }}
    >
      Só o título
    </Button>
  );
}
