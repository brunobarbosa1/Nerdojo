import { useMemo, useRef, useState } from 'react';
import { flushSync } from 'react-dom';
import { useAlterar, useQuadroAtual } from '@/api/alteracoes';
import type { Conta } from '@/api/contas';
import type { Cartao, Quadro as DadosDoQuadro } from '@/api/quadro';
import { NovoCartao } from '@/components/cartao/NovoCartao';
import { PainelDoCartao } from '@/components/cartao/PainelDoCartao';
import { DialogoDeAtalhos } from '@/components/DialogoDeAtalhos';
import { FiltroDeTags, FiltroIndisponivel } from '@/components/filtro/FiltroDeTags';
import { TagsSelecionadas } from '@/components/filtro/TagsSelecionadas';
import { ID_DO_FILTRO, ID_DO_QUADRO, idDoAtalho } from '@/components/quadro/idsDosCampos';
import { QuadroContext } from '@/components/quadro/contexto';
import { LinhaDeProgresso } from '@/components/quadro/LinhaDeProgresso';
import { Quadro } from '@/components/quadro/Quadro';
import { QuadroCarregando } from '@/components/quadro/QuadroCarregando';
import { QuadroVazio } from '@/components/quadro/QuadroVazio';
import { RodapeDeAtalhos } from '@/components/quadro/RodapeDeAtalhos';
import { Topo } from '@/components/quadro/Topo';
import { TopoFixo } from '@/components/quadro/TopoFixo';
import { GerenciarTags } from '@/components/tags/GerenciarTags';
import { Button } from '@/components/ui/button';
import { useCartaoAberto } from '@/hooks/useCartaoAberto';
import { useFiltroDoQuadro } from '@/hooks/useFiltroDoQuadro';
import { useHotkeys } from '@/hooks/useHotkeys';
import { useIsMobile } from '@/hooks/useIsMobile';
import { useTitulo } from '@/hooks/useTitulo';
import type { Coluna } from '@/lib/colunas';

interface QuadroCarregadoProps {
  conta: Conta;
  quadro: DadosDoQuadro;
  salvando: boolean;
}

interface Criacao {
  numero: number;
  coluna: Coluna;
  titulo: string;
  aberta: boolean;
}

function QuadroCarregado({ conta, quadro, salvando }: QuadroCarregadoProps) {
  const { cartoes, tags } = quadro;
  const alterar = useAlterar();
  const { selecionadas, filtrar } = useFiltroDoQuadro(tags);
  const [compositorEm, setCompositorEm] = useState<Coluna | null>(null);
  const [filtroAberto, setFiltroAberto] = useState(false);
  const [gerenciandoTags, setGerenciandoTags] = useState(false);
  const [atalhosAbertos, setAtalhosAbertos] = useState(false);
  const painel = useCartaoAberto(cartoes);
  const [criacao, setCriacao] = useState<Criacao>({ numero: 0, coluna: 'QueroAprender', titulo: '', aberta: false });
  const [criados, setCriados] = useState({ filtro: '', ids: [] as string[] });
  const [lugarDasAbas, setLugarDasAbas] = useState<HTMLElement | null>(null);
  const filtro = selecionadas.map(({ id }) => id).join();
  const criadosComEsteFiltro = criados.filtro === filtro ? criados.ids : [];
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
  const [carregouComCartoes] = useState(total > 0);

  useTitulo(painel.aberto && painel.cartao ? painel.cartao.titulo : 'Quadro');

  const guardarOrigemDoFoco = () => {
    origemDoFoco.current = document.activeElement as HTMLElement | null;
  };

  const criarCartao = (coluna: Coluna, titulo: string) => {
    guardarOrigemDoFoco();
    setCompositorEm(null);
    setCriacao(({ numero }) => ({ numero: numero + 1, coluna, titulo, aberta: true }));
  };

  const criarEmQueroAprender = () => {
    criarCartao('QueroAprender', '');
  };

  const comporEm = (coluna: Coluna | null) => {
    const anterior = compositorEm;
    flushSync(() => {
      setCompositorEm(coluna);
    });
    if (!coluna && anterior) {
      document.getElementById(idDoAtalho(anterior))?.focus();
    }
  };

  const mostrarCriado = (cartaoId: string) => {
    setCriados({ filtro, ids: [...criadosComEsteFiltro, cartaoId] });
  };

  const devolverFoco = () => {
    origemDoFoco.current?.focus();
  };

  const gerenciarTags = (origem: HTMLElement | null) => {
    origemDoFoco.current = origem;
    setFiltroAberto(false);
    setGerenciandoTags(true);
  };

  useHotkeys({
    n: criarEmQueroAprender,
    f: () => {
      setFiltroAberto(true);
    },
    '?': () => {
      guardarOrigemDoFoco();
      setAtalhosAbertos(true);
    },
  });

  return (
    <QuadroContext value={contexto}>
      <TopoFixo>
        <Topo
          conta={conta}
          vazio={total === 0}
          aoCriarCartao={criarEmQueroAprender}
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
        <div ref={setLugarDasAbas} className="contents" />
      </TopoFixo>
      {total === 0 ? (
        <QuadroVazio />
      ) : (
        <Quadro
          selecionadas={selecionadas}
          compositorEm={compositorEm}
          criados={criadosComEsteFiltro}
          lugarDasAbas={lugarDasAbas}
          escalonar={carregouComCartoes}
          coberto={painel.aberto}
          aoCompor={comporEm}
          aoCriar={mostrarCriado}
          aoDetalhar={criarCartao}
          aoAbrir={painel.abrir}
          aoLimparFiltro={() => {
            filtrar([]);
          }}
        />
      )}
      {painel.cartao && <PainelDoCartao cartao={painel.cartao} aberto={painel.aberto} aoFechar={painel.fechar} />}
      <NovoCartao
        key={criacao.numero}
        colunaInicial={criacao.coluna}
        tituloInicial={criacao.titulo}
        aberto={criacao.aberta}
        aoFechar={() => {
          setCriacao({ ...criacao, aberta: false });
        }}
        aoCriar={mostrarCriado}
        aoDevolverFoco={() => {
          const origem = origemDoFoco.current;
          const atalho = document.getElementById(idDoAtalho(criacao.coluna));
          (origem?.isConnected && origem !== document.body
            ? origem
            : (atalho ?? document.getElementById(ID_DO_QUADRO))
          )?.focus();
        }}
      />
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
  useTitulo('Quadro');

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
    <div className={isMobile ? 'relative flex h-dvh flex-col' : 'flex min-h-dvh flex-col'}>
      {quadro ? (
        <QuadroCarregado conta={conta} quadro={quadro} salvando={salvando} />
      ) : (
        <>
          <TopoFixo>
            <Topo conta={conta} filtro={<FiltroIndisponivel />} />
            {!falhou && <LinhaDeProgresso dominados={0} total={0} carregando />}
          </TopoFixo>
          {falhou ? <FalhaAoCarregar aoTentar={tentarDeNovo} /> : <QuadroCarregando />}
        </>
      )}
      {!isMobile && <RodapeDeAtalhos />}
    </div>
  );
}
