import { NerdojoLogo } from '@/components/marca/NerdojoLogo';
import { useTitulo } from '@/hooks/useTitulo';
import { PainelDoAcesso } from './PainelDoAcesso';

export function LayoutDeAcesso({ titulo, children }: { titulo: string; children: React.ReactNode }) {
  useTitulo(titulo);

  return (
    <div className="flex min-h-dvh">
      <main className="flex min-w-0 flex-[1_1_520px] flex-col px-5 py-6 sm:px-12 sm:py-8">
        <NerdojoLogo />
        <div className="flex flex-1 items-center justify-center pt-10 pb-[88px]">
          <div className="w-full max-w-[400px]">{children}</div>
        </div>
      </main>
      <PainelDoAcesso />
    </div>
  );
}
