import { useState } from 'react';
import type { Tag } from '@/api/quadro';
import type { DadosDaTag } from '@/api/tags';
import { CORES_DE_TAG, type CorDeTag } from '@/lib/coresDeTag';
import { MAXIMO_DE_TAGS_NO_CARTAO } from '@/lib/limites';
import { mesmoNome } from '@/lib/texto';
import { corMenosUsada } from './sugerirTags';

export interface EscolhaDeTags {
  tags: Tag[];
  aplicadas: Tag[];
  aoMudar: (tagIds: string[]) => void;
  aoCriar: (dados: DadosDaTag) => string;
}

export function useSeletorDeTags({ tags, aplicadas, aoMudar, aoCriar }: EscolhaDeTags) {
  const [texto, setTexto] = useState('');
  const [corEscolhida, setCorEscolhida] = useState<CorDeTag | null>(null);
  const cor = corEscolhida ?? corMenosUsada(tags);
  const ids = aplicadas.map(({ id }) => id);
  const cheio = ids.length >= MAXIMO_DE_TAGS_NO_CARTAO;

  const limpar = () => {
    setTexto('');
    setCorEscolhida(null);
  };

  const remover = (tagId: string) => {
    aoMudar(ids.filter((id) => id !== tagId));
  };

  return {
    texto,
    setTexto,
    limpar,
    cheio,
    remover,
    trocarCor: () => {
      const indice = CORES_DE_TAG.findIndex(({ id }) => id === cor);
      setCorEscolhida(CORES_DE_TAG[(indice + 1) % CORES_DE_TAG.length]?.id ?? cor);
    },
    lista: {
      tags,
      aplicadas: ids,
      texto,
      cor,
      cheio,
      podeCriar: !cheio && texto.trim() !== '' && !tags.some(({ nome }) => mesmoNome(nome, texto)),
      aoEscolherCor: setCorEscolhida,
      aoCriar: () => {
        aoMudar([...ids, aoCriar({ nome: texto.trim(), cor })]);
        limpar();
      },
      aoAlternar: (tagId: string) => {
        if (ids.includes(tagId)) {
          remover(tagId);
        } else {
          aoMudar([...ids, tagId]);
        }
        limpar();
      },
    },
  };
}
