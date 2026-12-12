import { cn } from 'cn';
import { CENA } from './roteiroDaPrevia';

const LINHA =
  'block w-fit -ml-1 text-[84px] leading-none tracking-[-0.055em] text-struck transition-colors duration-acesso';
const RISCO =
  "relative pb-0.5 font-light after:absolute after:top-[0.535em] after:-right-0.5 after:-left-0.5 after:h-[0.085em] after:origin-right after:scale-x-0 after:bg-foreground after:transition-transform after:duration-acesso after:ease-padrao after:content-['']";
const RISCADA = 'after:origin-left after:scale-x-100';
const ATUAL = 'text-foreground';

export function HeadlineRiscada({ cena }: { cena: number }) {
  const estudando = cena >= CENA.indoEstudar;
  const dominei = cena >= CENA.indoDominar;

  return (
    <div className="flex flex-col">
      <span className={cn(LINHA, RISCO, estudando ? RISCADA : ATUAL)}>Quero aprender</span>
      <span className={cn(LINHA, RISCO, dominei ? RISCADA : estudando && ATUAL)}>Estudando</span>
      <span className={cn(LINHA, 'font-normal', dominei && ATUAL)}>Dominei.</span>
      <span className="mt-[26px] text-xl leading-[1.3] tracking-[-0.02em] text-muted-foreground">
        Todo mestre já foi faixa branca.
      </span>
    </div>
  );
}
