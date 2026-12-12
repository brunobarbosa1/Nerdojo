import { Check } from 'lucide-react';
import { useState } from 'react';
import { excluirCartao, moverCartao } from '@/api/cartoes';
import type { Cartao } from '@/api/quadro';
import { criarTag } from '@/api/tags';
import { Kbd } from '@/components/Kbd';
import { useQuadro } from '@/components/quadro/contexto';
import { focarCartao } from '@/components/quadro/idsDosCampos';
import { rotuloDaColuna } from '@/lib/colunas';
import { emDiaEMes } from '@/lib/datas';
import { CampoDaColuna, CampoDaDescricao, CampoDeTags, CampoDoTitulo, contagem } from './CamposDoCartao';
import { ExcluirCartao } from './ExcluirCartao';
import { CabecalhoDoPainel, MioloDoPainel, MolduraDoPainel, RodapeDoPainel } from './MolduraDoPainel';
import { useRascunhoDoCartao } from './useRascunhoDoCartao';

interface PainelDoCartaoProps {
  cartao: Cartao;
  aberto: boolean;
  aoFechar: () => void;
}

function datasDoCartao({ criadoEm, movidoEm, coluna }: Cartao) {
  const criacao = `Criado em ${emDiaEMes(criadoEm)}`;
  return criadoEm === movidoEm
    ? criacao
    : `${criacao} · movido para ${rotuloDaColuna(coluna)} em ${emDiaEMes(movidoEm)}`;
}

function SituacaoDoSalvamento({ salvando }: { salvando: boolean }) {
  return (
    <span role="status" className="flex items-center gap-1.5 text-xs text-muted-foreground">
      {!salvando && <Check size={14} strokeWidth={1.5} className="max-md:hidden" aria-hidden />}
      {salvando ? 'Salvando…' : 'Salvo'}
    </span>
  );
}

function EdicaoDoCartao({ cartao, aoFechar }: Omit<PainelDoCartaoProps, 'aberto'>) {
  const { tags, alterar, salvando, tagsDoCartao } = useQuadro();
  const { titulo, descricao, porSalvar, mudar, concluir, mudarTags, descartar } = useRascunhoDoCartao(cartao);
  const [excluindo, setExcluindo] = useState(false);
  const situacao = <SituacaoDoSalvamento salvando={salvando || porSalvar} />;

  return (
    <>
      <CabecalhoDoPainel
        titulo={
          <>
            Cartão<span className="max-md:hidden"> · {rotuloDaColuna(cartao.coluna)}</span>
          </>
        }
      >
        {situacao}
      </CabecalhoDoPainel>
      <MioloDoPainel>
        <CampoDoTitulo
          titulo={titulo}
          invalido={titulo.trim() === ''}
          efeitoDoEnter="salva"
          aoMudar={(novo) => {
            mudar({ titulo: novo });
          }}
          aoTeclarEnter={(campo) => {
            campo.blur();
          }}
          aoSair={concluir}
        />
        <CampoDaColuna
          coluna={cartao.coluna}
          aoMudar={(coluna) => {
            alterar(moverCartao(cartao.id, { coluna, depoisDe: null, antesDe: null }));
          }}
        />
        <CampoDeTags
          tags={tags}
          aplicadas={tagsDoCartao(cartao)}
          aoMudar={mudarTags}
          aoCriar={(dados) => {
            const criacao = criarTag(dados);
            alterar(criacao);
            return criacao.tag.id;
          }}
        />
        <CampoDaDescricao
          descricao={descricao}
          aoMudar={(nova) => {
            mudar({ descricao: nova });
          }}
          aoSair={concluir}
        />
        <span className={contagem}>{datasDoCartao(cartao)}</span>
      </MioloDoPainel>
      <RodapeDoPainel>
        <ExcluirCartao
          titulo={cartao.titulo}
          aberto={excluindo}
          aoMudar={setExcluindo}
          aoExcluir={() => {
            descartar();
            aoFechar();
            alterar(excluirCartao(cartao.id));
          }}
        />
        <span className="ml-auto flex items-center gap-1.5 text-xs text-muted-foreground max-md:hidden">
          <Kbd>Esc</Kbd> fecha
        </span>
        <div className="ml-auto pr-2 md:hidden">{situacao}</div>
      </RodapeDoPainel>
    </>
  );
}

export function PainelDoCartao({ cartao, aberto, aoFechar }: PainelDoCartaoProps) {
  return (
    <MolduraDoPainel
      aberto={aberto}
      aoFechar={aoFechar}
      aoDevolverFoco={() => {
        focarCartao(cartao.id);
      }}
    >
      <EdicaoDoCartao key={cartao.id} cartao={cartao} aoFechar={aoFechar} />
    </MolduraDoPainel>
  );
}
