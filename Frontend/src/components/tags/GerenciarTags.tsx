import { Plus, Search } from 'lucide-react';
import { useRef, useState } from 'react';
import type { Tag } from '@/api/quadro';
import { criarTag, editarTag, excluirTag } from '@/api/tags';
import { corMenosUsada } from '@/components/cartao/sugerirTags';
import { useQuadro } from '@/components/quadro/contexto';
import { Button } from '@/components/ui/button';
import {
  Dialog,
  DialogClose,
  DialogCloseButton,
  DialogContent,
  DialogDescription,
  DialogTitle,
} from '@/components/ui/dialog';
import { contem, mesmoNome } from '@/lib/texto';
import { ExcluirTag } from './ExcluirTag';
import { MAXIMO_DE_TAGS } from '@/lib/limites';
import { COLUNAS_DA_TABELA, LinhaDeTag } from './LinhaDeTag';

const NOVA = 'nova';

const maisUsadasPrimeiro = (a: Tag, b: Tag) =>
  b.quantidadeDeCartoes - a.quantidadeDeCartoes || a.nome.localeCompare(b.nome, 'pt-BR');

function ConteudoDoGerenciador() {
  const { tags, alterar } = useQuadro();
  const [busca, setBusca] = useState('');
  const [criando, setCriando] = useState(false);
  const [corAberta, setCorAberta] = useState<string | null>(null);
  const [emExclusao, setEmExclusao] = useState<{ tag: Tag; aberto: boolean } | null>(null);
  const campoDeBusca = useRef<HTMLInputElement>(null);
  const botaoDeExcluir = useRef<HTMLButtonElement>(null);
  const encontradas = tags.filter(({ nome }) => contem(nome, busca)).sort(maisUsadasPrimeiro);

  const recusarNome = (nome: string, tagId?: string) => {
    if (!nome) {
      return 'O nome da tag deve ter entre 1 e 30 caracteres.';
    }
    const repetido = tags.some((tag) => tag.id !== tagId && mesmoNome(tag.nome, nome));
    return repetido ? 'Já existe uma tag com esse nome.' : null;
  };

  const alternarCor = (id: string) => () => {
    setCorAberta(corAberta === id ? null : id);
  };

  const fecharNova = () => {
    setCriando(false);
    setCorAberta(null);
  };

  return (
    <>
      <div className="flex items-start justify-between gap-3 pt-[22px] pr-5 pl-6">
        <div className="flex flex-col gap-1">
          <DialogTitle className="leading-[normal]">Gerenciar tags</DialogTitle>
          <DialogDescription className="text-[13px]">
            {tags.length === 1 ? '1 tag' : `${tags.length} tags`}
            <span className="font-mono text-[11px] leading-none">
              {' '}
              ({tags.length} de {MAXIMO_DE_TAGS})
            </span>
            . A cor aparece nos cartões e no filtro.
          </DialogDescription>
        </div>
        <DialogCloseButton className="max-md:size-11" />
      </div>
      <div className="flex gap-2 px-6 pt-[18px] pb-3">
        <label className="flex h-[38px] min-w-0 flex-1 items-center gap-2 rounded-lg border border-border bg-card px-3 focus-within:border-border-strong focus-within:shadow-halo max-md:h-11">
          <Search size={15} strokeWidth={1.5} className="shrink-0 text-muted-foreground" aria-hidden />
          <input
            ref={campoDeBusca}
            type="text"
            placeholder="Buscar tag…"
            aria-label="Buscar tag"
            autoComplete="off"
            value={busca}
            className="min-w-0 flex-1 bg-transparent text-sm outline-none placeholder:text-muted-foreground max-md:text-base"
            onChange={(evento) => {
              setBusca(evento.target.value);
            }}
          />
        </label>
        <Button
          variant="outline"
          className="h-[38px] gap-1.5 max-md:h-11"
          onClick={() => {
            setCriando(true);
          }}
        >
          <Plus size={15} strokeWidth={1.5} aria-hidden />
          Nova tag
        </Button>
      </div>
      <div className={`${COLUNAS_DA_TABELA} border-b border-border px-6 pb-1.5 text-[11px] text-muted-foreground`}>
        <span>Cor</span>
        <span className="pl-2.5">Nome</span>
        <span className="text-right">Cartões</span>
      </div>
      <ul className="max-h-[534px] min-h-0 flex-1 overflow-y-auto px-4 pt-1.5 pb-2">
        {criando && (
          <LinhaDeTag
            nova
            tag={{ nome: '', cor: corMenosUsada(tags), quantidadeDeCartoes: 0 }}
            corAberta={corAberta === NOVA}
            aoAbrirCor={alternarCor(NOVA)}
            recusarNome={recusarNome}
            aoExcluir={fecharNova}
            aoSalvar={(dados) => {
              alterar(criarTag(dados));
              fecharNova();
            }}
          />
        )}
        {encontradas.map((tag) => (
          <LinhaDeTag
            key={tag.id}
            tag={tag}
            corAberta={corAberta === tag.id}
            emExclusao={emExclusao?.aberto === true && emExclusao.tag.id === tag.id}
            aoAbrirCor={alternarCor(tag.id)}
            recusarNome={(nome) => recusarNome(nome, tag.id)}
            aoSalvar={(dados) => {
              alterar(editarTag(tag.id, dados));
            }}
            aoExcluir={(botao) => {
              botaoDeExcluir.current = botao;
              setEmExclusao({ tag, aberto: true });
            }}
          />
        ))}
        {encontradas.length === 0 && busca && (
          <li className="px-2 py-3 text-[13px] text-muted-foreground">Nenhuma tag com esse nome</li>
        )}
      </ul>
      <div className="flex items-center justify-between gap-2.5 border-t border-border py-3.5 pr-5 pl-6">
        <span className="text-xs text-muted-foreground">Mudanças salvas automaticamente</span>
        <DialogClose asChild>
          <Button className="px-4 max-md:h-11">Concluído</Button>
        </DialogClose>
      </div>
      {emExclusao && (
        <ExcluirTag
          {...emExclusao}
          aoMudar={(aberto) => {
            setEmExclusao({ ...emExclusao, aberto });
          }}
          aoDevolverFoco={() => {
            (botaoDeExcluir.current?.isConnected ? botaoDeExcluir : campoDeBusca).current?.focus();
          }}
          aoExcluir={() => {
            alterar(excluirTag(emExclusao.tag.id));
          }}
        />
      )}
    </>
  );
}

interface GerenciarTagsProps {
  aberto: boolean;
  aoFechar: () => void;
  aoDevolverFoco: () => void;
}

export function GerenciarTags({ aberto, aoFechar, aoDevolverFoco }: GerenciarTagsProps) {
  return (
    <Dialog open={aberto} onOpenChange={aoFechar}>
      <DialogContent
        tabIndex={-1}
        className="top-24 max-h-[calc(100dvh-8rem)] translate-y-0 overflow-hidden shadow-dialog max-md:top-4 max-md:max-h-[calc(100dvh-2rem)] sm:max-w-[600px]"
        onOpenAutoFocus={(evento) => {
          evento.preventDefault();
          (evento.currentTarget as HTMLElement).focus();
        }}
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          aoDevolverFoco();
        }}
      >
        <ConteudoDoGerenciador />
      </DialogContent>
    </Dialog>
  );
}
