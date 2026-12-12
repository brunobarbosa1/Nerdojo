import { useState } from 'react';
import { criarCartao } from '@/api/cartoes';
import { TagChip } from '@/components/TagChip';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import type { CorDeTag } from '@/lib/coresDeTag';
import { emUmaLinha } from '@/lib/texto';
import { TAMANHO_MAXIMO_DO_TITULO } from '@/lib/limites';
import { useQuadro } from './contexto';
import { ID_DO_PRIMEIRO_CARTAO } from './idsDosCampos';

const SUGESTOES: { nome: string; cor: CorDeTag }[] = [
  { nome: 'Inglês', cor: 'azul' },
  { nome: 'Violão', cor: 'laranja' },
  { nome: 'Finanças pessoais', cor: 'verde' },
  { nome: 'Programação', cor: 'violeta' },
];

const focarNoCampo = () => document.getElementById(ID_DO_PRIMEIRO_CARTAO)?.focus();

export function QuadroVazio() {
  const { alterar } = useQuadro();
  const [titulo, setTitulo] = useState('');

  return (
    <main className="flex flex-1 items-center justify-center px-5 pt-12 pb-24 md:px-8">
      <div className="flex w-full max-w-[560px] flex-col items-center text-center">
        <div
          aria-hidden
          className="mb-10 flex flex-col items-center text-[clamp(44px,13vw,64px)] leading-[1.02] font-light tracking-[-0.055em] whitespace-nowrap"
        >
          <span>Quero aprender</span>
          <span className="text-ghost-strong">Estudando</span>
          <span className="text-ghost-soft">Dominei</span>
        </div>
        <h2 className="mb-2.5 text-[26px] font-normal tracking-[-0.03em]">O que você quer aprender primeiro?</h2>
        <p className="mb-6 text-sm leading-normal text-muted-foreground">
          Comece por um assunto. Ele entra em “Quero aprender” e você move quando começar a estudar.
        </p>
        <form
          className="flex w-full gap-2 max-md:flex-col"
          onSubmit={(evento) => {
            evento.preventDefault();
            if (titulo.trim()) {
              alterar(criarCartao({ titulo: titulo.trim(), coluna: 'QueroAprender' }));
            } else {
              focarNoCampo();
            }
          }}
        >
          <label htmlFor={ID_DO_PRIMEIRO_CARTAO} className="sr-only">
            Título do primeiro cartão
          </label>
          <Input
            id={ID_DO_PRIMEIRO_CARTAO}
            type="text"
            autoComplete="off"
            placeholder="Ex.: Inglês para viagem"
            maxLength={TAMANHO_MAXIMO_DO_TITULO}
            value={titulo}
            className="h-[46px] border-border-strong md:flex-1"
            onChange={(evento) => {
              setTitulo(emUmaLinha(evento.target.value));
            }}
          />
          <Button type="submit" className="h-[46px] px-[18px] text-sm">
            Criar cartão
          </Button>
        </form>
        <div className="mt-4 flex flex-wrap items-center justify-center gap-1.5 text-xs text-muted-foreground">
          Sugestões:
          {SUGESTOES.map(({ nome, cor }) => (
            <button
              key={nome}
              type="button"
              className="flex rounded-md max-md:h-11 max-md:items-center"
              onClick={() => {
                setTitulo(nome);
                focarNoCampo();
              }}
            >
              <TagChip nome={nome} cor={cor} className="h-6 px-[9px]" />
            </button>
          ))}
        </div>
      </div>
    </main>
  );
}
