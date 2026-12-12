import { useEffect, useEffectEvent } from 'react';

const CAMPOS_DE_TEXTO = 'input, textarea, select, [contenteditable]';
const INTERFACE_OCUPADA = '[role="dialog"], [role="alertdialog"], [role="menu"], [data-slot="cartao-arrastado"]';

export function useHotkeys(acoes: Record<string, () => void>) {
  const aoTeclar = useEffectEvent((evento: KeyboardEvent) => {
    const acao = acoes[evento.key.toLowerCase()];
    const comModificador = evento.ctrlKey || evento.metaKey || evento.altKey;
    const digitando = evento.target instanceof Element && evento.target.closest(CAMPOS_DE_TEXTO);
    if (!acao || comModificador || evento.repeat || digitando || document.querySelector(INTERFACE_OCUPADA)) {
      return;
    }
    evento.preventDefault();
    acao();
  });

  useEffect(() => {
    document.addEventListener('keydown', aoTeclar);
    return () => {
      document.removeEventListener('keydown', aoTeclar);
    };
  }, []);
}
