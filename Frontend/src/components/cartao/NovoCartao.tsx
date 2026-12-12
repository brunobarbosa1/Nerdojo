import { useRef, useState } from 'react';
import { criarCartao } from '@/api/cartoes';
import { criarTag } from '@/api/tags';
import { useQuadro } from '@/components/quadro/contexto';
import { focarCartao } from '@/components/quadro/idsDosCampos';
import {
  AlertDialog,
  AlertDialogActions,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog';
import { Button } from '@/components/ui/button';
import type { Coluna } from '@/lib/colunas';
import { CampoDaColuna, CampoDaDescricao, CampoDeTags, CampoDoTitulo } from './CamposDoCartao';
import { CabecalhoDoPainel, MioloDoPainel, MolduraDoPainel, RodapeDoPainel } from './MolduraDoPainel';

interface NovoCartaoProps {
  colunaInicial: Coluna;
  tituloInicial: string;
  aberto: boolean;
  aoFechar: () => void;
  aoCriar: (cartaoId: string) => void;
  aoDevolverFoco: () => void;
}

export function NovoCartao(props: NovoCartaoProps) {
  const { colunaInicial, tituloInicial, aberto, aoFechar, aoCriar, aoDevolverFoco } = props;
  const { tags, alterar } = useQuadro();
  const [titulo, setTitulo] = useState(tituloInicial);
  const [descricao, setDescricao] = useState('');
  const [coluna, setColuna] = useState(colunaInicial);
  const [tagIds, setTagIds] = useState<string[]>([]);
  const [tagsNovas, setTagsNovas] = useState<ReturnType<typeof criarTag>[]>([]);
  const [tituloRecusado, setTituloRecusado] = useState(false);
  const [descartando, setDescartando] = useState(false);
  const campoDoTitulo = useRef<HTMLTextAreaElement>(null);
  const criado = useRef<string | null>(null);

  const todasAsTags = [
    ...tags,
    ...tagsNovas.map(({ tag }) => tag).filter(({ id }) => !tags.some((tag) => tag.id === id)),
  ];
  const aplicadas = tagIds.flatMap((id) => todasAsTags.find((tag) => tag.id === id) ?? []);
  const preenchido = titulo.trim() !== '' || descricao.trim() !== '' || aplicadas.length > 0;
  const semTitulo = titulo.trim() === '';

  const pedirParaDescartar = () => {
    setDescartando(true);
  };

  const criar = () => {
    if (criado.current) {
      return;
    }
    if (semTitulo) {
      setTituloRecusado(true);
      campoDoTitulo.current?.focus();
      return;
    }
    const idsAplicados = aplicadas.map(({ id }) => id);
    tagsNovas.filter(({ tag }) => idsAplicados.includes(tag.id)).forEach(alterar);
    const criacao = criarCartao({
      titulo: titulo.trim(),
      descricao: descricao.trim() || null,
      coluna,
      tagIds: idsAplicados,
    });
    alterar(criacao);
    criado.current = criacao.cartaoId;
    aoCriar(criacao.cartaoId);
    aoFechar();
  };

  return (
    <MolduraDoPainel
      aberto={aberto}
      campoInicial={campoDoTitulo}
      confirmarAntesDeFechar={preenchido ? pedirParaDescartar : undefined}
      aoFechar={aoFechar}
      aoDevolverFoco={() => {
        if (criado.current) {
          focarCartao(criado.current);
        } else {
          aoDevolverFoco();
        }
      }}
    >
      <CabecalhoDoPainel titulo="Novo cartão" />
      <MioloDoPainel>
        <CampoDoTitulo
          campo={campoDoTitulo}
          titulo={titulo}
          invalido={tituloRecusado && semTitulo}
          efeitoDoEnter="cria"
          placeholder="Título do cartão"
          aoMudar={setTitulo}
          aoTeclarEnter={criar}
        />
        <CampoDaColuna coluna={coluna} aoMudar={setColuna} />
        <CampoDeTags
          tags={todasAsTags}
          aplicadas={aplicadas}
          aoMudar={setTagIds}
          aoCriar={(dados) => {
            const criacao = criarTag(dados);
            setTagsNovas((anteriores) => [...anteriores, criacao]);
            return criacao.tag.id;
          }}
        />
        <CampoDaDescricao descricao={descricao} aoMudar={setDescricao} />
      </MioloDoPainel>
      <RodapeDoPainel>
        <div className="flex flex-1 justify-end gap-2">
          <Button
            variant="outline"
            className="max-md:h-11 max-md:flex-1 max-md:rounded-[10px] max-md:text-sm"
            onClick={preenchido ? pedirParaDescartar : aoFechar}
          >
            Cancelar
          </Button>
          <Button className="max-md:h-11 max-md:flex-1 max-md:rounded-[10px] max-md:text-sm" onClick={criar}>
            Criar cartão
          </Button>
        </div>
      </RodapeDoPainel>
      <AlertDialog open={descartando} onOpenChange={setDescartando}>
        <AlertDialogContent>
          <AlertDialogTitle>Descartar cartão?</AlertDialogTitle>
          <AlertDialogDescription>O que você preencheu será perdido.</AlertDialogDescription>
          <AlertDialogActions recusa="Continuar editando" acao="Descartar cartão" onConfirm={aoFechar} />
        </AlertDialogContent>
      </AlertDialog>
    </MolduraDoPainel>
  );
}
