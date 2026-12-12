import { useCallback, useMemo, useRef, useState } from 'react';
import { useAlterar, useQuadroAtual } from '@/api/alteracoes';
import { acharCartao } from '@/api/cartoes';
import type { Conta } from '@/api/contas';
import type { Cartao, Quadro as DadosDoQuadro } from '@/api/quadro';
import { GavetaDoCartao } from '@/components/cartao/GavetaDoCartao';
import { PainelDoCartao } from '@/components/cartao/PainelDoCartao';
import { DialogoDeAtalhos } from '@/components/DialogoDeAtalhos';
import { FiltroDeTags, FiltroIndisponivel } from '@/components/filtro/FiltroDeTags';
import { TagsSelecionadas } from '@/components/filtro/TagsSelecionadas';
import { ID_DO_FILTRO, ID_DO_PRIMEIRO_CARTAO, idDoCompositor } from '@/components/quadro/idsDosCampos';
import { QuadroContext } from '@/components/quadro/contexto';
import { LinhaDeProgresso } from '@/components/quadro/LinhaDeProgresso';
import { Quadro } from '@/components/quadro/Quadro';
import { QuadroCarregando } from '@/components/quadro/QuadroCarregando';
import { QuadroVazio } from '@/components/quadro/QuadroVazio';
import { RodapeDeAtalhos } from '@/components/quadro/RodapeDeAtalhos';
import { Topo } from '@/components/quadro/Topo';
import { GerenciarTags } from '@/components/tags/GerenciarTags';
import { Button } from '@/components/ui/button';
import { useFiltroDoQuadro } from '@/hooks/useFiltroDoQuadro';
import { useHotkeys } from '@/hooks/useHotkeys';
import { useIsMobile } from '@/hooks/useIsMobile';
import type { Coluna } from '@/lib/colunas';

interface QuadroCarregadoProps {
  conta: Conta;
  quadro: DadosDoQuadro;
  salvando: boolean;
}

function QuadroCarregado({ conta, quadro, salvando }: QuadroCarregadoProps) {
  const { cartoes, tags } = quadro;
  const alterar = useAlterar();
  const isMobile = useIsMobile();
  const { selecionadas, filtrar } = useFiltroDoQuadro(tags);
  const [compositorEm, setCompositorEm] = useState<Coluna | null>(null);
  const [filtroAberto, setFiltroAberto] = useState(false);
  const [gerenciandoTags, setGerenciandoTags] = useState(false);
  const [atalhosAbertos, setAtalhosAbertos] = useState(false);
  const [painel, setPainel] = useState({ cartaoId: '', aberto: false });
  const origemDoFoco = useRef<HTMLElement | null>(null);

  const contexto = useMemo(() => {
    const tagsPorId = new Map(tags.map((tag) => [tag.id, tag]));
    return {
      cartoes,
      tags,
      salvando,
      alterar,
      tagsDoCartao: (cartao: Cartao) => cartao.tagIds.flatMap((id) => tagsPorId.get(id) ?? []),
    };
  }, [cartoes, tags, salvando, alterar]);

  const total = Object.values(cartoes).flat().length;
  const cartaoDoPainel = acharCartao(cartoes, painel.cartaoId);
  const Painel = isMobile ? GavetaDoCartao : PainelDoCartao;

  const criarCartao = () => {
    const idDoCampo = total === 0 ? ID_DO_PRIMEIRO_CARTAO : idDoCompositor('QueroAprender');
    setCompositorEm('QueroAprender');
    document.getElementById(idDoCampo)?.focus();
  };

  const devolverFoco = () => {
    origemDoFoco.current?.focus();
  };

  const gerenciarTags = (origem: HTMLElement | null) => {
    origemDoFoco.current = origem;
    setFiltroAberto(false);
    setGerenciandoTags(true);
  };

  const abrirPainel = useCallback((cartaoId: string) => {
    setPainel({ cartaoId, aberto: true });
  }, []);

  useHotkeys({
    n: criarCartao,
    f: () => {
      setFiltroAberto(true);
    },
    '?': () => {
      origemDoFoco.current = document.activeElement as HTMLElement | null;
      setAtalhosAbertos(true);
    },
  });

  return (
    <QuadroContext value={contexto}>
      <Topo
        conta={conta}
        aoCriarCartao={criarCartao}
        aoGerenciarTags={gerenciarTags}
        filtro={
          <FiltroDeTags
            selecionadas={selecionadas}
            aberto={filtroAberto}
            aoAbrir={setFiltroAberto}
            aoFiltrar={filtrar}
            aoGerenciar={() => {
              gerenciarTags(document.getElementById(ID_DO_FILTRO));
            }}
          />
        }
        tagsSelecionadas={
          selecionadas.length > 0 && <TagsSelecionadas selecionadas={selecionadas} aoFiltrar={filtrar} />
        }
      />
      <LinhaDeProgresso dominados={cartoes.Dominei.length} total={total} />
      {total === 0 ? (
        <QuadroVazio />
      ) : (
        <Quadro
          selecionadas={selecionadas}
          compositorEm={compositorEm}
          aoCompor={setCompositorEm}
          aoAbrir={abrirPainel}
          aoLimparFiltro={() => {
            filtrar([]);
          }}
        />
      )}
      {cartaoDoPainel && (
        <Painel
          key={cartaoDoPainel.id}
          cartao={cartaoDoPainel}
          aberto={painel.aberto}
          aoFechar={() => {
            setPainel({ ...painel, aberto: false });
          }}
        />
      )}
      <GerenciarTags
        aberto={gerenciandoTags}
        aoFechar={() => {
          setGerenciandoTags(false);
        }}
        aoDevolverFoco={devolverFoco}
      />
      <DialogoDeAtalhos aberto={atalhosAbertos} aoMudar={setAtalhosAbertos} aoDevolverFoco={devolverFoco} />
    </QuadroContext>
  );
}

function FalhaAoCarregar({ aoTentar }: { aoTentar: () => void }) {
  return (
    <main role="alert" className="flex flex-1 flex-col items-center justify-center gap-4 p-6 text-center text-sm">
      <p>Não foi possível carregar o seu quadro.</p>
      <Button variant="outline" className="max-md:h-11" onClick={aoTentar}>
        Tentar de novo
      </Button>
    </main>
  );
}

export function QuadroPage({ conta }: { conta: Conta }) {
  const { quadro, salvando, falhou, tentarDeNovo } = useQuadroAtual();
  const isMobile = useIsMobile();

  return (
    <div className={isMobile ? 'flex h-dvh flex-col' : 'flex min-h-dvh flex-col'}>
      {quadro ? (
        <QuadroCarregado conta={conta} quadro={quadro} salvando={salvando} />
      ) : (
        <>
          <Topo conta={conta} filtro={<FiltroIndisponivel />} />
          {falhou ? <FalhaAoCarregar aoTentar={tentarDeNovo} /> : <QuadroCarregando />}
        </>
      )}
      {!isMobile && <RodapeDeAtalhos />}
    </div>
  );
}
