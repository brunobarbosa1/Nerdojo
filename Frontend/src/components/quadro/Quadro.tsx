import { cadaColuna, type Cartao, type Tag } from '@/api/quadro';
import { useIsMobile } from '@/hooks/useIsMobile';
import { COLUNAS, type Coluna as IdDaColuna } from '@/lib/colunas';
import { AreaDeArrasto, type Arrasto } from './AreaDeArrasto';
import { Coluna } from './Coluna';
import { useQuadro } from './contexto';
import { FiltroSemResultado } from './FiltroSemResultado';
import { ID_DO_QUADRO } from './idsDosCampos';
import { QuadroEmAbas } from './QuadroEmAbas';

interface QuadroProps {
  selecionadas: Tag[];
  compositorEm: IdDaColuna | null;
  criados: string[];
  lugarDasAbas: HTMLElement | null;
  escalonar: boolean;
  coberto: boolean;
  aoCompor: (coluna: IdDaColuna | null) => void;
  aoCriar: (cartaoId: string) => void;
  aoDetalhar: (coluna: IdDaColuna, titulo: string) => void;
  aoAbrir: (cartaoId: string) => void;
  aoLimparFiltro: () => void;
}

export function Quadro(props: QuadroProps) {
  const { selecionadas, compositorEm, criados, lugarDasAbas, escalonar, coberto, aoLimparFiltro, ...acoes } = props;
  const { cartoes } = useQuadro();
  const isMobile = useIsMobile();
  const filtrado = selecionadas.length > 0;
  const aparece = ({ id, tagIds }: Cartao) =>
    !filtrado || selecionadas.some((tag) => tagIds.includes(tag.id)) || criados.includes(id);
  const visiveis = cadaColuna((coluna) => cartoes[coluna].filter(aparece));
  const semResultado = filtrado &&
    !compositorEm &&
    Object.values(visiveis).every((daColuna) => daColuna.length === 0) && (
      <FiltroSemResultado selecionadas={selecionadas} aoLimpar={aoLimparFiltro} />
    );

  const propriedadesDa = (coluna: IdDaColuna, arrasto: Arrasto | null) => ({
    coluna,
    cartoes: visiveis[coluna],
    total: cartoes[coluna].length,
    filtrado,
    arrasto,
    compondo: compositorEm === coluna,
    somenteCabecalho: Boolean(semResultado),
    ...acoes,
  });

  return (
    <AreaDeArrasto visiveis={visiveis} somenteNaColuna={isMobile} escalonar={escalonar} coberto={coberto}>
      {(arrasto, observarArea) =>
        isMobile ? (
          <main
            ref={observarArea}
            id={ID_DO_QUADRO}
            tabIndex={-1}
            className="absolute inset-0 flex flex-col outline-none"
          >
            <QuadroEmAbas
              colunaCom={(coluna) => propriedadesDa(coluna, arrasto)}
              semResultado={semResultado}
              lugarDasAbas={lugarDasAbas}
            />
          </main>
        ) : (
          <main
            ref={observarArea}
            id={ID_DO_QUADRO}
            tabIndex={-1}
            className="outline-none grid flex-1 grid-cols-3 content-start items-start gap-6 px-8 pt-8 pb-7"
          >
            {COLUNAS.map(({ id }) => (
              <Coluna key={id} {...propriedadesDa(id, arrasto)} />
            ))}
            {semResultado}
          </main>
        )
      }
    </AreaDeArrasto>
  );
}
