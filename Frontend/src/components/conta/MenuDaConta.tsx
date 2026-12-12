import { useMutation } from '@tanstack/react-query';
import { ChevronDown, KeyRound, LogOut, Monitor, Moon, Sun, Tags } from 'lucide-react';
import { useTheme } from 'next-themes';
import { useRef, useState } from 'react';
import { temStatus } from '@/api/cliente';
import { sair, type Conta } from '@/api/contas';
import { fecharSessao } from '@/api/sessao';
import { Avatar, AvatarFallback } from '@/components/ui/avatar';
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
import { avisarErro } from '@/lib/avisos';
import { mensagemDaFalha } from '@/lib/falhas';
import { iniciais } from '@/lib/iniciais';
import { TrocarSenha } from './TrocarSenha';

const TEMAS = [
  { id: 'light', rotulo: 'Claro', icone: Sun },
  { id: 'dark', rotulo: 'Escuro', icone: Moon },
  { id: 'system', rotulo: 'Sistema', icone: Monitor },
];

function EscolhaDeTema() {
  const { theme, setTheme } = useTheme();

  return (
    <div className="flex min-h-[34px] items-center max-md:min-h-12 justify-between pr-1 pl-2 text-[13px]">
      <span id="rotulo-do-tema">Tema</span>
      <DropdownMenuRadioGroup
        value={theme}
        onValueChange={setTheme}
        aria-labelledby="rotulo-do-tema"
        className="flex gap-0.5 rounded-lg bg-muted p-0.5"
      >
        {TEMAS.map(({ id, rotulo, icone: Icone }) => (
          <DropdownMenuRadioItem
            key={id}
            value={id}
            aria-label={rotulo}
            title={rotulo}
            className="h-6 w-8 max-md:size-11 border border-transparent text-muted-foreground data-[state=checked]:bg-card data-[state=checked]:text-foreground data-[state=checked]:border-border"
            onSelect={(evento) => {
              evento.preventDefault();
            }}
          >
            <Icone size={14} strokeWidth={1.5} aria-hidden />
          </DropdownMenuRadioItem>
        ))}
      </DropdownMenuRadioGroup>
    </div>
  );
}

interface MenuDaContaProps {
  conta: Conta;
  aoGerenciarTags?: ((origem: HTMLElement | null) => void) | undefined;
}

export function MenuDaConta({ conta, aoGerenciarTags }: MenuDaContaProps) {
  const botao = useRef<HTMLButtonElement>(null);
  const [trocandoSenha, setTrocandoSenha] = useState(false);
  const saida = useMutation({
    mutationFn: sair,
    onSuccess: fecharSessao,
    onError: (erro) => {
      if (!temStatus(erro, 401)) {
        avisarErro(mensagemDaFalha(erro));
      }
    },
  });

  return (
    <>
      <DropdownMenu>
        <DropdownMenuTrigger
          ref={botao}
          aria-label="Menu da conta"
          className="flex items-center justify-center gap-1 rounded-full text-muted-foreground max-md:size-11 md:border md:border-border md:bg-card md:py-[3px] md:pr-1 md:pl-[3px]"
        >
          <Avatar className="max-md:size-8">
            <AvatarFallback className="max-md:text-xs">{iniciais(conta.nome)}</AvatarFallback>
          </Avatar>
          <ChevronDown size={14} strokeWidth={1.5} className="max-md:hidden" aria-hidden />
        </DropdownMenuTrigger>
        <DropdownMenuContent align="end" className="w-[248px]">
          <DropdownMenuLabel className="flex flex-col gap-0.5">
            <span className="truncate text-sm font-medium">{conta.nome}</span>
            <span className="truncate text-xs text-muted-foreground">{conta.email}</span>
          </DropdownMenuLabel>
          <DropdownMenuSeparator />
          <EscolhaDeTema />
          <DropdownMenuSeparator />
          {aoGerenciarTags && (
            <DropdownMenuItem
              onSelect={() => {
                aoGerenciarTags(botao.current);
              }}
            >
              <Tags size={15} strokeWidth={1.5} aria-hidden />
              Gerenciar tags
            </DropdownMenuItem>
          )}
          <DropdownMenuItem
            onSelect={() => {
              setTrocandoSenha(true);
            }}
          >
            <KeyRound size={15} strokeWidth={1.5} aria-hidden />
            Trocar senha
          </DropdownMenuItem>
          <DropdownMenuItem
            className="items-start py-2"
            onSelect={() => {
              saida.mutate();
            }}
          >
            <LogOut size={15} strokeWidth={1.5} className="mt-px" aria-hidden />
            <span className="flex flex-col gap-0.5">
              Sair
              <span className="text-xs text-muted-foreground">Em todos os aparelhos</span>
            </span>
          </DropdownMenuItem>
        </DropdownMenuContent>
      </DropdownMenu>
      <TrocarSenha aberto={trocandoSenha} aoMudar={setTrocandoSenha} aoDevolverFoco={() => botao.current?.focus()} />
    </>
  );
}
