import { useLayoutEffect, useState } from 'react';

export interface LinkDoEmail {
  conta: string;
  token: string;
}

function lerDoEndereco(): LinkDoEmail | null {
  const partes = new Map(
    window.location.hash
      .slice(1)
      .split('&')
      .map((parte) => {
        const separador = parte.indexOf('=');
        return [parte.slice(0, separador), parte.slice(separador + 1)] as const;
      }),
  );
  const conta = partes.get('conta');
  const token = partes.get('token');

  return conta && token ? { conta, token } : null;
}

function apagarDoEndereco() {
  window.history.replaceState(window.history.state, '', window.location.pathname);
}

export function useLinkDoEmail() {
  const [link, setLink] = useState(lerDoEndereco);

  useLayoutEffect(() => {
    const lerEApagar = () => {
      if (window.location.hash === '') {
        return;
      }
      setLink(lerDoEndereco());
      apagarDoEndereco();
    };
    lerEApagar();
    window.addEventListener('hashchange', lerEApagar);
    return () => {
      window.removeEventListener('hashchange', lerEApagar);
    };
  }, []);

  return link;
}
