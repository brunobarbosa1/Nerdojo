import { Check } from 'lucide-react';
import { useId, useState } from 'react';
import { excluirCartao, moverCartao } from '@/api/cartoes';
import type { Cartao } from '@/api/quadro';
import { useQuadro } from '@/components/quadro/contexto';
import { Textarea } from '@/components/ui/textarea';
import { ToggleGroup, ToggleGroupItem } from '@/components/ui/toggle-group';
import { COLUNAS, rotuloDaColuna, type Coluna } from '@/lib/colunas';
import { emDiaEMes } from '@/lib/datas';
import { emUmaLinha } from '@/lib/texto';
import { ExcluirCartao } from './ExcluirCartao';
import { SeletorDeTags } from './SeletorDeTags';
import { TagsNaGaveta } from './TagsNaGaveta';
import { TAMANHO_MAXIMO_DO_TITULO, TAMANHO_MAXIMO_DA_DESCRICAO, MAXIMO_DE_TAGS_NO_CARTAO } from '@/lib/limites';
import { useRascunhoDoCartao } from './useRascunhoDoCartao';

const contagem = 'font-mono text-[11px] text-muted-foreground';

function datasDoCartao({ criadoEm, movidoEm, coluna }: Cartao) {
  const criacao = `Criado em ${emDiaEMes(criadoEm)}`;
  return criadoEm === movidoEm
    ? criacao
    : `${criacao} · movido para ${rotuloDaColuna(coluna)} em ${emDiaEMes(movidoEm)}`;
}

function SituacaoDoSalvamento({ salvando, comIcone }: { salvando: boolean; comIcone: boolean }) {
  return (
    <span role="status" className="flex items-center gap-1.5 text-xs text-muted-foreground">
      {comIcone && !salvando && <Check size={14} strokeWidth={1.5} aria-hidden />}
      {salvando ? 'Salvando…' : 'Salvo'}
    </span>
  );
}

interface PartesDoCartao {
  situacao: (comIcone: boolean) => React.ReactNode;
  corpo: React.ReactNode;
  exclusao: React.ReactNode;
}

interface CorpoDoCartaoProps {
  cartao: Cartao;
  naGaveta?: boolean;
  aoExcluir: () => void;
  children: (partes: PartesDoCartao) => React.ReactNode;
}

export function CorpoDoCartao({ cartao, naGaveta = false, aoExcluir, children }: CorpoDoCartaoProps) {
  const id = useId();
  const { alterar, salvando, tagsDoCartao } = useQuadro();
  const { titulo, descricao, porSalvar, mudar, concluir, mudarTags, descartar } = useRascunhoDoCartao(cartao);
  const [excluindo, setExcluindo] = useState(false);
  const tags = tagsDoCartao(cartao);
  const semTitulo = titulo.trim() === '';

  const corpo = (
    <>
      <div className="flex flex-col gap-1.5">
        <label htmlFor={`${id}-titulo`} className="sr-only">
          Título
        </label>
        <div className="relative -mx-2.5 grid text-2xl leading-[1.2] font-normal tracking-[-0.035em] wrap-anywhere md:text-[28px]">
          <span
            aria-hidden
            className="invisible col-start-1 row-start-1 min-h-11 border border-transparent px-2.5 pt-[7.5px] pb-[4.5px] whitespace-pre-wrap md:min-h-12 md:py-1.5"
          >
            {titulo}{' '}
          </span>
          <textarea
            id={`${id}-titulo`}
            rows={1}
            maxLength={TAMANHO_MAXIMO_DO_TITULO}
            value={titulo}
            aria-invalid={semTitulo || undefined}
            aria-describedby={`${id}-titulo-dica`}
            className="col-start-1 row-start-1 h-full resize-none overflow-hidden rounded-lg border border-transparent bg-transparent px-2.5 pt-[7.5px] pb-[4.5px] outline-none md:py-1.5 hover:border-border focus:border-border-strong focus:bg-card focus:shadow-halo aria-invalid:border-destructive"
            onChange={(evento) => {
              mudar({ titulo: emUmaLinha(evento.target.value) });
            }}
            onKeyDown={(evento) => {
              if (evento.key === 'Enter') {
                evento.preventDefault();
                if (!evento.shiftKey) {
                  evento.currentTarget.blur();
                }
              }
            }}
            onBlur={concluir}
          />
        </div>
        <span
          id={`${id}-titulo-dica`}
          className={semTitulo ? 'text-[13px] text-destructive' : `self-end ${contagem} max-md:hidden`}
        >
          {semTitulo
            ? 'O título do cartão deve ter entre 1 e 100 caracteres.'
            : `${titulo.length}/${TAMANHO_MAXIMO_DO_TITULO} · Enter salva`}
        </span>
      </div>
      <div className="flex flex-col gap-2">
        <span id={`${id}-coluna`} className="text-[13px] font-medium">
          Coluna
        </span>
        <ToggleGroup
          type="single"
          aria-labelledby={`${id}-coluna`}
          value={cartao.coluna}
          className="max-md:rounded-[10px]"
          onValueChange={(coluna: Coluna | '') => {
            if (coluna) {
              alterar(moverCartao(cartao.id, { coluna, depoisDe: null, antesDe: null }));
            }
          }}
        >
          {COLUNAS.map((coluna) => (
            <ToggleGroupItem
              key={coluna.id}
              value={coluna.id}
              className="max-md:relative max-md:h-[38px] max-md:rounded-lg max-md:after:absolute max-md:after:inset-x-0 max-md:after:-inset-y-[3px]"
            >
              {coluna.rotulo}
            </ToggleGroupItem>
          ))}
        </ToggleGroup>
      </div>
      <div className="flex flex-col gap-2">
        <div className="flex items-baseline justify-between">
          <span className="text-[13px] font-medium">Tags</span>
          <span className={contagem}>
            {tags.length}/{MAXIMO_DE_TAGS_NO_CARTAO}
          </span>
        </div>
        {naGaveta ? (
          <TagsNaGaveta aplicadas={tags} aoMudar={mudarTags} />
        ) : (
          <SeletorDeTags aplicadas={tags} aoMudar={mudarTags} />
        )}
      </div>
      <div className="flex flex-col gap-2 max-md:flex-1">
        <div className="flex items-baseline justify-between">
          <label htmlFor={`${id}-descricao`} className="text-[13px] font-medium">
            Descrição
          </label>
          <span className={contagem}>
            {descricao.length}/{TAMANHO_MAXIMO_DA_DESCRICAO}
          </span>
        </div>
        <Textarea
          id={`${id}-descricao`}
          maxLength={TAMANHO_MAXIMO_DA_DESCRICAO}
          value={descricao}
          className="min-h-[200px] resize-y max-md:min-h-[140px] max-md:flex-1 max-md:resize-none max-md:rounded-[10px] max-md:text-[15px] max-md:leading-[1.55]"
          onChange={(evento) => {
            mudar({ descricao: evento.target.value });
          }}
          onBlur={concluir}
        />
      </div>
      <span className={contagem}>{datasDoCartao(cartao)}</span>
    </>
  );

  return children({
    corpo,
    situacao: (comIcone) => <SituacaoDoSalvamento salvando={salvando || porSalvar} comIcone={comIcone} />,
    exclusao: (
      <ExcluirCartao
        titulo={cartao.titulo}
        aberto={excluindo}
        aoMudar={setExcluindo}
        aoExcluir={() => {
          descartar();
          alterar(excluirCartao(cartao.id));
          aoExcluir();
        }}
      />
    ),
  });
}
