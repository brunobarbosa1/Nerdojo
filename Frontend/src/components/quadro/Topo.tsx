import { Plus } from 'lucide-react';
import type { Conta } from '@/api/contas';
import { MenuDaConta } from '@/components/conta/MenuDaConta';
import { NerdojoLogo } from '@/components/marca/NerdojoLogo';
import { Button } from '@/components/ui/button';

interface TopoProps {
  conta: Conta;
  filtro?: React.ReactNode;
  tagsSelecionadas?: React.ReactNode;
  vazio?: boolean;
  aoCriarCartao?: () => void;
  aoGerenciarTags?: (origem: HTMLElement | null) => void;
}

export function Topo({ conta, filtro, tagsSelecionadas, vazio = false, aoCriarCartao, aoGerenciarTags }: TopoProps) {
  return (
    <>
      <header className="flex h-[61px] shrink-0 items-center border-b border-border pr-3 pl-4 md:h-auto md:min-h-[65px] md:gap-5 md:px-8 md:py-3.5">
        <h1 className="flex md:flex-1">
          <NerdojoLogo />
        </h1>
        <div className="flex items-center justify-center gap-1.5 max-md:ml-auto md:min-w-0 md:flex-wrap">
          {filtro}
          <div className="contents max-md:hidden">{tagsSelecionadas}</div>
        </div>
        <div className="flex items-center justify-end gap-3 md:flex-1">
          <Button
            variant={vazio ? 'outline' : 'default'}
            className="pr-2.5 disabled:opacity-100 max-md:hidden"
            onClick={aoCriarCartao}
            disabled={!aoCriarCartao}
          >
            <Plus size={15} strokeWidth={1.5} aria-hidden />
            Novo cartão
            <span
              aria-hidden
              className="flex size-[18px] items-center justify-center rounded-sm border border-current/30 font-mono text-[11px] font-normal opacity-80"
            >
              N
            </span>
          </Button>
          <MenuDaConta conta={conta} aoGerenciarTags={aoGerenciarTags} />
        </div>
      </header>
      {tagsSelecionadas && (
        <div className="flex shrink-0 items-center gap-1.5 overflow-x-auto border-b border-border px-4 py-1.5 md:hidden">
          {tagsSelecionadas}
        </div>
      )}
    </>
  );
}
