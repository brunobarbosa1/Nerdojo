import { cn } from 'cn';
import { ChevronDown, Trash2, X } from 'lucide-react';
import { useId, useState } from 'react';
import type { Tag } from '@/api/quadro';
import type { DadosDaTag } from '@/api/tags';
import { SeletorDeCor } from '@/components/cartao/SeletorDeCor';
import { PontoDaTag } from '@/components/TagChip';
import { Button } from '@/components/ui/button';
import { TAMANHO_MAXIMO_DO_NOME_DA_TAG } from '@/lib/limites';
import { contarCartoes, emUmaLinha } from '@/lib/texto';

export const COLUNAS_DA_TABELA = 'grid grid-cols-[52px_minmax(0,1fr)_96px_40px] items-center';

interface LinhaDeTagProps {
  tag: Pick<Tag, 'nome' | 'cor' | 'quantidadeDeCartoes'>;
  nova?: boolean;
  corAberta: boolean;
  emExclusao?: boolean;
  aoAbrirCor: () => void;
  aoSalvar: (dados: DadosDaTag) => void;
  recusarNome: (nome: string) => string | null;
  aoExcluir: (botao: HTMLButtonElement) => void;
}

export function LinhaDeTag(props: LinhaDeTagProps) {
  const { tag, nova = false, corAberta, emExclusao = false, aoAbrirCor, aoSalvar, recusarNome, aoExcluir } = props;
  const id = useId();
  const [nome, setNome] = useState<string | null>(null);
  const [cor, setCor] = useState(tag.cor);
  const [recusa, setRecusa] = useState<string | null>(null);
  const corAtual = nova ? cor : tag.cor;
  const descricao = nova ? 'da nova tag' : `da tag ${tag.nome}`;

  const concluirNome = () => {
    const novoNome = (nome ?? tag.nome).trim();
    if (novoNome === tag.nome) {
      setNome(null);
      return;
    }
    const motivo = recusarNome(novoNome);
    setRecusa(motivo);
    setNome(null);
    if (!motivo) {
      aoSalvar({ nome: novoNome, cor: corAtual });
    }
  };

  return (
    <li className={cn('flex flex-col rounded-lg', (corAberta || emExclusao) && 'bg-muted')}>
      <div className={cn(COLUNAS_DA_TABELA, 'min-h-11 px-2')}>
        <button
          type="button"
          aria-label={`Cor ${descricao}`}
          aria-expanded={corAberta}
          className="flex h-[30px] w-10 items-center gap-1 rounded-md px-1.5 text-muted-foreground hover:bg-muted hover:text-foreground max-md:h-11 max-md:w-11"
          onMouseDown={(evento) => {
            evento.preventDefault();
          }}
          onClick={aoAbrirCor}
        >
          <PontoDaTag cor={corAtual} className="size-3.5" />
          <ChevronDown size={12} strokeWidth={1.5} aria-hidden />
        </button>
        <input
          type="text"
          autoFocus={nova}
          autoComplete="off"
          aria-label={`Nome ${descricao}`}
          aria-invalid={recusa ? true : undefined}
          aria-describedby={recusa ? `${id}-recusa` : undefined}
          maxLength={TAMANHO_MAXIMO_DO_NOME_DA_TAG}
          value={nome ?? tag.nome}
          className="h-8 w-full min-w-0 rounded-md border border-transparent bg-transparent px-2.5 text-sm outline-none hover:border-border focus:border-border-strong focus:bg-card focus:shadow-halo max-md:h-11 max-md:text-base"
          onChange={(evento) => {
            setNome(emUmaLinha(evento.target.value));
            setRecusa(null);
          }}
          onBlur={() => {
            if (!nova || nome?.trim()) {
              concluirNome();
            }
          }}
          onKeyDown={(evento) => {
            if (evento.key === 'Enter') {
              evento.preventDefault();
              if (nova) {
                concluirNome();
              } else {
                evento.currentTarget.blur();
              }
            }
          }}
        />
        <span className="text-right font-mono text-xs whitespace-nowrap text-muted-foreground">
          {contarCartoes(tag.quantidadeDeCartoes)}
        </span>
        <Button
          variant="ghost"
          aria-label={nova ? 'Descartar a nova tag' : `Excluir tag ${tag.nome}`}
          className={cn(
            'size-[30px] justify-self-end rounded-md p-0 max-md:-mr-1 max-md:h-11 max-md:w-11',
            emExclusao && 'text-destructive',
          )}
          onMouseDown={(evento) => {
            evento.preventDefault();
          }}
          onClick={({ currentTarget }) => {
            aoExcluir(currentTarget);
          }}
        >
          {nova ? <X size={15} strokeWidth={1.5} aria-hidden /> : <Trash2 size={15} strokeWidth={1.5} aria-hidden />}
        </Button>
      </div>
      {recusa && (
        <p id={`${id}-recusa`} role="alert" className="pr-2 pb-2 pl-[70px] text-[13px] text-destructive">
          {recusa}
        </p>
      )}
      {corAberta && (
        <div className="flex flex-wrap items-center gap-2 px-3.5 pt-1 pb-3.5 max-md:px-2">
          <SeletorDeCor
            rotulo={`Cor ${descricao}`}
            cor={corAtual}
            aoEscolher={(escolhida) => {
              if (nova) {
                setCor(escolhida);
              } else {
                aoSalvar({ nome: tag.nome, cor: escolhida });
              }
            }}
          />
          {!nova && (
            <span className="ml-2 text-xs text-muted-foreground">Muda em {contarCartoes(tag.quantidadeDeCartoes)}</span>
          )}
        </div>
      )}
    </li>
  );
}
