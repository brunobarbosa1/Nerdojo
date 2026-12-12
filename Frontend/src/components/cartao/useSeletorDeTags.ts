import { useState } from 'react';
import type { Tag } from '@/api/quadro';
import { criarTag } from '@/api/tags';
import { useQuadro } from '@/components/quadro/contexto';
import { CORES_DE_TAG, type CorDeTag } from '@/lib/coresDeTag';
import { corMenosUsada, sugerirTags } from './sugerirTags';

export function useSeletorDeTags(aplicadas: Tag[], aoMudar: (tagIds: string[]) => void) {
  const { tags, alterar } = useQuadro();
  const [texto, setTexto] = useState('');
  const [corEscolhida, setCorEscolhida] = useState<CorDeTag | null>(null);
  const cor = corEscolhida ?? corMenosUsada(tags);

  const limpar = () => {
    setTexto('');
    setCorEscolhida(null);
  };

  const aplicar = (tagId: string) => {
    aoMudar([...aplicadas.map(({ id }) => id), tagId]);
    limpar();
  };

  return {
    texto,
    setTexto,
    limpar,
    trocarCor: () => {
      const indice = CORES_DE_TAG.findIndex(({ id }) => id === cor);
      setCorEscolhida(CORES_DE_TAG[(indice + 1) % CORES_DE_TAG.length]?.id ?? cor);
    },
    sugestoes: {
      ...sugerirTags(tags, aplicadas, texto),
      texto,
      cor,
      aoEscolherCor: setCorEscolhida,
      aoCriar: () => {
        const criacao = criarTag({ nome: texto.trim(), cor });
        alterar(criacao);
        aplicar(criacao.tagId);
      },
      aoAplicar: (tag: Tag) => {
        aplicar(tag.id);
      },
    },
  };
}
