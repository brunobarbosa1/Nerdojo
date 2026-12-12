import { useCallback, useMemo } from 'react';
import { useLocation, useNavigate } from 'react-router';
import { idNaApi, idNaTela } from '@/api/identidades';
import type { Tag } from '@/api/quadro';

export function useFiltroDoQuadro(tags: Tag[]) {
  const { search } = useLocation();
  const navigate = useNavigate();

  const selecionadas = useMemo(() => {
    const ids = new URLSearchParams(search).get('tags')?.split(',').map(idNaTela) ?? [];
    return [...new Set(ids)].map((id) => tags.find((tag) => tag.id === id)).filter((tag) => tag !== undefined);
  }, [search, tags]);

  const filtrar = useCallback(
    (tagIds: string[]) => {
      const ids = tagIds.map(idNaApi).filter((id) => id !== null);
      void navigate({ search: ids.length > 0 ? `?tags=${ids.join(',')}` : '' }, { replace: true, flushSync: true });
    },
    [navigate],
  );

  return { selecionadas, filtrar };
}
