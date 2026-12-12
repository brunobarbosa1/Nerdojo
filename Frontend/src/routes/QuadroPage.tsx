import type { Conta } from '@/api/contas';
import { MenuDaConta } from '@/components/conta/MenuDaConta';
import { NerdojoLogo } from '@/components/marca/NerdojoLogo';

export function QuadroPage({ conta }: { conta: Conta }) {
  return (
    <div className="flex min-h-dvh flex-col">
      <header className="flex items-center justify-between border-b border-border px-8 py-3.5">
        <h1>
          <NerdojoLogo />
        </h1>
        <MenuDaConta conta={conta} />
      </header>
      <main className="flex-1" />
    </div>
  );
}
