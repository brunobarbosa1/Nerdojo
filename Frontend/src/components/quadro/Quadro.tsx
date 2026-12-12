import { useState } from 'react';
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
  aoCompor: (coluna: IdDaColuna | null) => void;
  aoAbrir: (cartaoId: string) => void;
  aoLimparFiltro: () => void;
}

export function Quadro({ selecionadas, compositorEm, aoCompor, aoAbrir, aoLimparFiltro }: QuadroProps) {
  const { cartoes } = useQuadro();
  const isMobile = useIsMobile();
  const [criados, setCriados] = useState({ filtro: '', ids: [] as string[] });
  const filtro = selecionadas.map(({ id }) => id).join();
  const filtrado = filtro !== '';
  const criadosComEsteFiltro = criados.filtro === filtro ? criados.ids : [];
  const aparece = ({ id, tagIds }: Cartao) =>
    !filtrado || selecionadas.some((tag) => tagIds.includes(tag.id)) || criadosComEsteFiltro.includes(id);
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
    aoCompor,
    aoAbrir,
    aoCriar: (cartaoId: string) => {
      setCriados({ filtro, ids: [...criadosComEsteFiltro, cartaoId] });
    },
  });

  return (
    <AreaDeArrasto visiveis={visiveis} somenteNaColuna={isMobile}>
      {(arrasto) =>
        isMobile ? (
          <main id={ID_DO_QUADRO} tabIndex={-1} className="outline-none flex min-h-0 flex-1 flex-col">
            <QuadroEmAbas colunaCom={(coluna) => propriedadesDa(coluna, arrasto)} semResultado={semResultado} />
          </main>
        ) : (
          <main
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
