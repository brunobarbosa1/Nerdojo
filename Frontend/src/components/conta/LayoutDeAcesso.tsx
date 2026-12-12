import { NerdojoLogo } from '@/components/marca/NerdojoLogo';
import { HeadlineRiscada } from './HeadlineRiscada';
import { PreviaDoQuadro } from './PreviaDoQuadro';

export function LayoutDeAcesso({ children }: { children: React.ReactNode }) {
  return (
    <div className="flex min-h-dvh">
      <main className="flex min-w-0 flex-[1_1_520px] flex-col px-5 py-6 sm:px-12 sm:py-8">
        <NerdojoLogo />
        <div className="flex flex-1 items-center justify-center pt-10 pb-[88px]">
          <div className="w-full max-w-[400px]">{children}</div>
        </div>
      </main>
      <aside
        aria-hidden
        className="hidden min-w-0 flex-[1_1_560px] flex-col justify-between gap-12 overflow-hidden border-l border-border bg-card bg-[radial-gradient(var(--grid-dot)_1px,transparent_1.2px)] bg-size-[24px_24px] p-14 min-[1080px]:flex [@media(max-height:860px)]:gap-6 [@media(max-height:860px)]:py-8"
      >
        <PreviaDoQuadro />
        <HeadlineRiscada />
      </aside>
    </div>
  );
}
