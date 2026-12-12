import { useState } from 'react';
import { criarCartao } from '@/api/cartoes';
import { Button } from '@/components/ui/button';
import { rotuloDaColuna, type Coluna } from '@/lib/colunas';
import { emUmaLinha } from '@/lib/texto';
import { TAMANHO_MAXIMO_DO_TITULO } from '@/lib/limites';
import { useQuadro } from './contexto';
import { idDoCompositor } from './idsDosCampos';

interface CompositorDeCartaoProps {
  coluna: Coluna;
  aoCriar: (cartaoId: string) => void;
  aoDetalhar: (titulo: string) => void;
  aoFechar: () => void;
}

export function CompositorDeCartao({ coluna, aoCriar, aoDetalhar, aoFechar }: CompositorDeCartaoProps) {
  const { alterar } = useQuadro();
  const [titulo, setTitulo] = useState('');
  const id = idDoCompositor(coluna);

  return (
    <form
      className="flex flex-col gap-2.5 rounded-lg border border-border-strong bg-card p-3 shadow-halo"
      onSubmit={(evento) => {
        evento.preventDefault();
        if (titulo.trim()) {
          const criacao = criarCartao({ titulo: titulo.trim(), coluna });
          alterar(criacao);
          aoCriar(criacao.cartaoId);
          setTitulo('');
        }
        document.getElementById(id)?.focus();
      }}
      onKeyDown={(evento) => {
        if (evento.key === 'Escape') {
          evento.preventDefault();
          aoFechar();
        }
      }}
    >
      <label htmlFor={id} className="sr-only">
        Título do novo cartão em {rotuloDaColuna(coluna)}
      </label>
      <input
        id={id}
        type="text"
        autoFocus
        autoComplete="off"
        maxLength={TAMANHO_MAXIMO_DO_TITULO}
        value={titulo}
        className="px-1 py-0.5 text-sm font-medium outline-none max-md:text-base"
        onChange={(evento) => {
          setTitulo(emUmaLinha(evento.target.value));
        }}
      />
      <div className="flex items-center gap-1.5">
        <Button type="submit" variant="outline" className="h-7 rounded-md px-2.5 text-[12.5px] max-md:h-11 max-md:px-4">
          Adicionar
        </Button>
        <Button
          variant="ghost"
          className="h-7 rounded-md px-2 text-[12.5px] max-md:h-11 max-md:px-4"
          onClick={aoFechar}
        >
          Cancelar
        </Button>
        <button
          type="button"
          className="rounded-xs px-1 text-[12.5px] text-muted-foreground underline decoration-border-strong underline-offset-[3px] hover:text-foreground max-md:h-11 max-md:text-sm"
          onClick={() => {
            aoDetalhar(titulo);
          }}
        >
          Mais detalhes
        </button>
        <span className="ml-auto font-mono text-[11px] text-muted-foreground">
          {titulo.length}/{TAMANHO_MAXIMO_DO_TITULO}
        </span>
      </div>
    </form>
  );
}
