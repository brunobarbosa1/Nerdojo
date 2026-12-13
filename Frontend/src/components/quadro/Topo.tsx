import { Plus } from 'lucide-react';
import type { Conta } from '@/api/contas';
import { MenuDaConta } from '@/components/conta/MenuDaConta';
import { NerdojoLogo } from '@/components/marca/NerdojoLogo';
import { Button } from '@/components/ui/button';
import { Skeleton } from '@/components/ui/skeleton';
import { BordaSemProgresso, LinhaDeProgresso } from './LinhaDeProgresso';
import type { Progresso } from './progresso';
import { TextoDoProgresso } from './TextoDoProgresso';

interface TopoProps {
  conta: Conta;
  filtro?: React.ReactNode;
  tagsSelecionadas?: React.ReactNode;
  progresso?: Progresso;
  carregando?: boolean;
  aoCriarCartao?: () => void;
  aoGerenciarTags?: (origem: HTMLElement | null) => void;
}

export function Topo(props: TopoProps) {
  const { conta, filtro, tagsSelecionadas, progresso, carregando, aoCriarCartao, aoGerenciarTags } = props;
  const vazio = progresso?.total === 0;

  return (
    <>
      <header className="flex h-[60px] shrink-0 items-center pr-3 pl-4 md:h-auto md:min-h-16 md:gap-5 md:px-8 md:py-3.5">
        <h1 className="flex md:flex-1">
          <NerdojoLogo />
        </h1>
        <div className="flex items-center justify-center gap-1.5 max-md:ml-auto md:min-w-0 md:flex-wrap">
          {filtro}
          <div className="contents max-md:hidden">{tagsSelecionadas}</div>
        </div>
        <div className="flex items-center justify-end gap-3 md:flex-1">
          {carregando && (
            <span className="depois-da-espera max-md:hidden">
              <Skeleton className="mr-1 h-2.5 w-[84px]" />
            </span>
          )}
          {progresso && !vazio && (
            <TextoDoProgresso progresso={progresso} distanciaDoTooltip={24} className="mr-1 h-8 max-md:hidden" />
          )}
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
          <MenuDaConta
            conta={conta}
            progresso={progresso && !vazio && <TextoDoProgresso progresso={progresso} className="h-11 px-1" />}
            aoGerenciarTags={aoGerenciarTags}
          />
        </div>
      </header>
      {progresso ? <LinhaDeProgresso {...progresso} /> : <BordaSemProgresso />}
      {tagsSelecionadas && (
        <div className="flex shrink-0 items-center gap-1.5 overflow-x-auto border-b border-border px-4 py-1.5 md:hidden">
          {tagsSelecionadas}
        </div>
      )}
    </>
  );
}
