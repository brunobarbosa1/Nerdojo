import { HeadlineRiscada } from './HeadlineRiscada';
import { PreviaDoQuadro } from './PreviaDoQuadro';
import { cenaDo } from './roteiroDaPrevia';
import { usePassoDaPrevia } from './usePassoDaPrevia';

export function PainelDoAcesso() {
  const passo = usePassoDaPrevia();

  return (
    <aside
      aria-hidden
      className="hidden min-w-0 flex-[1_1_560px] flex-col justify-between gap-12 overflow-hidden border-l border-border bg-card bg-[radial-gradient(var(--grid-dot)_1px,transparent_1.2px)] bg-size-[24px_24px] p-14 min-[1080px]:flex [@media(max-height:860px)]:gap-6 [@media(max-height:860px)]:py-8"
    >
      <PreviaDoQuadro passo={passo} />
      <HeadlineRiscada cena={cenaDo(passo)} />
    </aside>
  );
}
