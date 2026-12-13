import { ChevronDown, KeyRound, LogOut, Monitor, Moon, Sun, Tags } from 'lucide-react';
import { useTheme } from 'next-themes';
import { useRef, useState } from 'react';
import type { Conta } from '@/api/contas';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import { Drawer, DrawerContent, DrawerTitle, DrawerTrigger } from '@/components/ui/drawer';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu';
import { ToggleGroup, ToggleGroupItem } from '@/components/ui/toggle-group';
import { useIsMobile } from '@/hooks/useIsMobile';
import { iniciais } from '@/lib/iniciais';
import { SairDaConta } from './SairDaConta';
import { TrocarSenha } from './TrocarSenha';

const TEMAS = [
  { id: 'light', rotulo: 'Claro', icone: Sun },
  { id: 'dark', rotulo: 'Escuro', icone: Moon },
  { id: 'system', rotulo: 'Sistema', icone: Monitor },
];

const ROTULO_DO_TEMA = 'rotulo-do-tema';

interface AcaoDaConta {
  rotulo: string;
  detalhe?: string;
  icone: typeof Tags;
  aoEscolher: () => void;
}

interface MenuProps {
  conta: Conta;
  progresso: React.ReactNode;
  acoes: AcaoDaConta[];
  botao: React.Ref<HTMLButtonElement>;
}

function BotaoDaConta({ nome, ...props }: { nome: string } & React.ComponentProps<'button'>) {
  return (
    <button
      type="button"
      aria-label="Menu da conta"
      className="flex items-center justify-center gap-1 rounded-full text-muted-foreground max-md:size-11 md:border md:border-border md:bg-card md:py-[3px] md:pr-1 md:pl-[3px]"
      {...props}
    >
      <Avatar className="max-md:size-8">
        <AvatarFallback className="max-md:text-xs">{iniciais(nome)}</AvatarFallback>
      </Avatar>
      <ChevronDown size={14} strokeWidth={1.5} className="max-md:hidden" aria-hidden />
    </button>
  );
}

function ConteudoDaAcao({ icone: Icone, rotulo, detalhe }: AcaoDaConta) {
  return (
    <>
      <Icone strokeWidth={1.5} className="mt-px size-[18px] shrink-0 self-start md:size-[15px]" aria-hidden />
      <span className="flex flex-col items-start gap-0.5">
        {rotulo}
        {detalhe && <span className="text-xs text-muted-foreground">{detalhe}</span>}
      </span>
    </>
  );
}

function MenuSuspenso({ conta, acoes, botao }: Omit<MenuProps, 'progresso'>) {
  const { theme, setTheme } = useTheme();

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <BotaoDaConta ref={botao} nome={conta.nome} />
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-[248px]">
        <DropdownMenuLabel className="flex flex-col gap-0.5">
          <span className="truncate text-sm font-medium">{conta.nome}</span>
          <span className="truncate text-xs text-muted-foreground">{conta.email}</span>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <div className="flex min-h-[34px] items-center justify-between pr-1 pl-2 text-[13px]">
          <span id={ROTULO_DO_TEMA}>Tema</span>
          <DropdownMenuRadioGroup
            value={theme}
            onValueChange={setTheme}
            aria-labelledby={ROTULO_DO_TEMA}
            className="flex gap-0.5 rounded-lg bg-muted p-0.5"
          >
            {TEMAS.map(({ id, rotulo, icone: Icone }) => (
              <DropdownMenuRadioItem
                key={id}
                value={id}
                aria-label={rotulo}
                title={rotulo}
                className="h-6 w-8 border border-transparent text-muted-foreground data-[state=checked]:border-border data-[state=checked]:bg-card data-[state=checked]:text-foreground"
                onSelect={(evento) => {
                  evento.preventDefault();
                }}
              >
                <Icone size={14} strokeWidth={1.5} aria-hidden />
              </DropdownMenuRadioItem>
            ))}
          </DropdownMenuRadioGroup>
        </div>
        <DropdownMenuSeparator />
        {acoes.map((acao) => (
          <DropdownMenuItem key={acao.rotulo} className="py-2" onSelect={acao.aoEscolher}>
            <ConteudoDaAcao {...acao} />
          </DropdownMenuItem>
        ))}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}

function MenuEmGaveta({ conta, progresso, acoes, botao }: MenuProps) {
  const { theme, setTheme } = useTheme();
  const [aberto, setAberto] = useState(false);
  const escolhida = useRef<AcaoDaConta | null>(null);

  return (
    <Drawer open={aberto} onOpenChange={setAberto}>
      <DrawerTrigger asChild>
        <BotaoDaConta ref={botao} nome={conta.nome} />
      </DrawerTrigger>
      <DrawerContent
        className="pb-[max(16px,env(safe-area-inset-bottom))]"
        onCloseAutoFocus={(evento) => {
          if (escolhida.current) {
            evento.preventDefault();
            escolhida.current.aoEscolher();
            escolhida.current = null;
          }
        }}
      >
        <DrawerTitle className="sr-only">Menu da conta</DrawerTitle>
        <div className="flex flex-col gap-0.5 border-b border-border px-5 pt-4 pb-3.5">
          <span className="truncate text-base font-medium">{conta.nome}</span>
          <span className="truncate text-[13px] text-muted-foreground">{conta.email}</span>
        </div>
        {progresso && (
          <div className="flex items-center justify-between border-b border-border py-1 pr-4 pl-5 text-[15px]">
            Progresso
            {progresso}
          </div>
        )}
        <div className="flex items-center justify-between border-b border-border py-2 pr-4 pl-5 text-[15px]">
          <span id={ROTULO_DO_TEMA}>Tema</span>
          <ToggleGroup
            type="single"
            value={theme ?? ''}
            aria-labelledby={ROTULO_DO_TEMA}
            onValueChange={(escolhido) => {
              if (escolhido) {
                setTheme(escolhido);
              }
            }}
          >
            {TEMAS.map(({ id, rotulo, icone: Icone }) => (
              <ToggleGroupItem
                key={id}
                value={id}
                aria-label={rotulo}
                className="flex h-11 w-12 items-center justify-center"
              >
                <Icone size={18} strokeWidth={1.5} aria-hidden />
              </ToggleGroupItem>
            ))}
          </ToggleGroup>
        </div>
        <div className="flex flex-col overflow-y-auto px-2 pt-2">
          {acoes.map((acao) => (
            <button
              key={acao.rotulo}
              type="button"
              className="flex min-h-12 items-center gap-3 rounded-[10px] px-3 py-3 text-left text-[15px] active:bg-muted"
              onClick={() => {
                escolhida.current = acao;
                setAberto(false);
              }}
            >
              <ConteudoDaAcao {...acao} />
            </button>
          ))}
        </div>
      </DrawerContent>
    </Drawer>
  );
}

interface MenuDaContaProps {
  conta: Conta;
  progresso?: React.ReactNode;
  aoGerenciarTags?: ((origem: HTMLElement | null) => void) | undefined;
}

export function MenuDaConta({ conta, progresso, aoGerenciarTags }: MenuDaContaProps) {
  const isMobile = useIsMobile();
  const botao = useRef<HTMLButtonElement>(null);
  const [trocandoSenha, setTrocandoSenha] = useState(false);
  const [saindo, setSaindo] = useState(false);

  const devolverFoco = () => {
    botao.current?.focus();
  };

  const gerenciarTags: AcaoDaConta = {
    rotulo: 'Gerenciar tags',
    icone: Tags,
    aoEscolher: () => aoGerenciarTags?.(botao.current),
  };
  const acoes: AcaoDaConta[] = [
    ...(aoGerenciarTags ? [gerenciarTags] : []),
    {
      rotulo: 'Trocar senha',
      icone: KeyRound,
      aoEscolher: () => {
        setTrocandoSenha(true);
      },
    },
    {
      rotulo: 'Sair',
      detalhe: 'Em todos os aparelhos',
      icone: LogOut,
      aoEscolher: () => {
        setSaindo(true);
      },
    },
  ];

  return (
    <>
      {isMobile ? (
        <MenuEmGaveta conta={conta} progresso={progresso} acoes={acoes} botao={botao} />
      ) : (
        <MenuSuspenso conta={conta} acoes={acoes} botao={botao} />
      )}
      <TrocarSenha aberto={trocandoSenha} aoMudar={setTrocandoSenha} aoDevolverFoco={devolverFoco} />
      <SairDaConta aberto={saindo} aoMudar={setSaindo} aoDevolverFoco={devolverFoco} />
    </>
  );
}
