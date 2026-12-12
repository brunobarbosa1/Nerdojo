import { useId } from 'react';
import { Textarea } from '@/components/ui/textarea';
import { ToggleGroup, ToggleGroupItem } from '@/components/ui/toggle-group';
import { useIsMobile } from '@/hooks/useIsMobile';
import { COLUNAS, type Coluna } from '@/lib/colunas';
import { MAXIMO_DE_TAGS_NO_CARTAO, TAMANHO_MAXIMO_DA_DESCRICAO, TAMANHO_MAXIMO_DO_TITULO } from '@/lib/limites';
import { emUmaLinha } from '@/lib/texto';
import { SeletorDeTags } from './SeletorDeTags';
import { TagsNaGaveta } from './TagsNaGaveta';
import type { EscolhaDeTags } from './useSeletorDeTags';

export const contagem = 'font-mono text-[11px] text-muted-foreground';

interface CampoDoTituloProps {
  campo?: React.Ref<HTMLTextAreaElement>;
  titulo: string;
  invalido: boolean;
  efeitoDoEnter: string;
  placeholder?: string;
  aoMudar: (titulo: string) => void;
  aoTeclarEnter: (campo: HTMLTextAreaElement) => void;
  aoSair?: () => void;
}

export function CampoDoTitulo(props: CampoDoTituloProps) {
  const { campo, titulo, invalido, efeitoDoEnter, placeholder, aoMudar, aoTeclarEnter, aoSair } = props;
  const id = useId();

  return (
    <div className="flex flex-col gap-1.5">
      <label htmlFor={id} className="sr-only">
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
          ref={campo}
          id={id}
          rows={1}
          maxLength={TAMANHO_MAXIMO_DO_TITULO}
          value={titulo}
          placeholder={placeholder}
          aria-invalid={invalido || undefined}
          aria-describedby={`${id}-dica`}
          className="col-start-1 row-start-1 h-full resize-none overflow-hidden rounded-lg border border-transparent bg-transparent px-2.5 pt-[7.5px] pb-[4.5px] outline-none placeholder:text-muted-foreground md:py-1.5 hover:border-border focus:border-border-strong focus:bg-card focus:shadow-halo aria-invalid:border-destructive"
          onChange={(evento) => {
            aoMudar(emUmaLinha(evento.target.value));
          }}
          onKeyDown={(evento) => {
            if (evento.key === 'Enter') {
              evento.preventDefault();
              if (!evento.shiftKey && !evento.nativeEvent.isComposing) {
                aoTeclarEnter(evento.currentTarget);
              }
            }
          }}
          onBlur={aoSair}
        />
      </div>
      <span
        id={`${id}-dica`}
        className={invalido ? 'text-[13px] text-destructive' : `self-end ${contagem} max-md:hidden`}
      >
        {invalido
          ? 'O título do cartão deve ter entre 1 e 100 caracteres.'
          : `${titulo.length}/${TAMANHO_MAXIMO_DO_TITULO} · Enter ${efeitoDoEnter}`}
      </span>
    </div>
  );
}

export function CampoDaColuna({ coluna, aoMudar }: { coluna: Coluna; aoMudar: (coluna: Coluna) => void }) {
  const id = useId();

  return (
    <div className="flex flex-col gap-2">
      <span id={id} className="text-[13px] font-medium">
        Coluna
      </span>
      <ToggleGroup
        type="single"
        aria-labelledby={id}
        value={coluna}
        className="max-md:rounded-[10px]"
        onValueChange={(escolhida: Coluna | '') => {
          if (escolhida) {
            aoMudar(escolhida);
          }
        }}
      >
        {COLUNAS.map(({ id: opcao, rotulo }) => (
          <ToggleGroupItem
            key={opcao}
            value={opcao}
            className="max-md:relative max-md:h-[38px] max-md:rounded-lg max-md:after:absolute max-md:after:inset-x-0 max-md:after:-inset-y-[3px]"
          >
            {rotulo}
          </ToggleGroupItem>
        ))}
      </ToggleGroup>
    </div>
  );
}

export function CampoDeTags(escolha: EscolhaDeTags) {
  const Seletor = useIsMobile() ? TagsNaGaveta : SeletorDeTags;

  return (
    <div className="flex flex-col gap-2">
      <div className="flex items-baseline justify-between">
        <span className="text-[13px] font-medium">Tags</span>
        <span className={contagem}>
          {escolha.aplicadas.length}/{MAXIMO_DE_TAGS_NO_CARTAO}
        </span>
      </div>
      <Seletor {...escolha} />
    </div>
  );
}

interface CampoDaDescricaoProps {
  descricao: string;
  aoMudar: (descricao: string) => void;
  aoSair?: () => void;
}

export function CampoDaDescricao({ descricao, aoMudar, aoSair }: CampoDaDescricaoProps) {
  const id = useId();

  return (
    <div className="flex flex-col gap-2 max-md:flex-1">
      <div className="flex items-baseline justify-between">
        <label htmlFor={id} className="text-[13px] font-medium">
          Descrição
        </label>
        <span className={contagem}>
          {descricao.length}/{TAMANHO_MAXIMO_DA_DESCRICAO}
        </span>
      </div>
      <Textarea
        id={id}
        maxLength={TAMANHO_MAXIMO_DA_DESCRICAO}
        value={descricao}
        className="min-h-[200px] resize-y max-md:min-h-[140px] max-md:flex-1 max-md:resize-none max-md:rounded-[10px] max-md:text-[15px] max-md:leading-[1.55]"
        onChange={(evento) => {
          aoMudar(evento.target.value);
        }}
        onBlur={aoSair}
      />
    </div>
  );
}
