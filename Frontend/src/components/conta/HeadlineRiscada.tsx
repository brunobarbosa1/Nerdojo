const LINHA = 'block w-fit -ml-1 text-[84px] leading-none tracking-[-0.055em]';
const RISCO =
  "relative pb-0.5 font-light text-struck after:absolute after:top-[0.535em] after:-right-0.5 after:-left-0.5 after:h-[0.085em] after:bg-foreground after:content-['']";

export function HeadlineRiscada() {
  return (
    <div className="flex flex-col">
      <span className={`${LINHA} ${RISCO}`}>Quero aprender</span>
      <span className={`${LINHA} ${RISCO}`}>Estudando</span>
      <span className={`${LINHA} font-normal`}>Dominei.</span>
      <span className="mt-[26px] text-xl leading-[1.3] tracking-[-0.02em] text-muted-foreground">
        Todo mestre já foi faixa branca.
      </span>
    </div>
  );
}
