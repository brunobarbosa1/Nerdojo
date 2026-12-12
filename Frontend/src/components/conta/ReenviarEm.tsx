import { useEffect, useState } from 'react';
import { Button } from '@/components/ui/button';
import { emRelogio } from '@/lib/espera';

const ESPERA = 60;

interface ReenviarEmProps {
  rotulo: string;
  aoReenviar: () => Promise<unknown>;
}

export function ReenviarEm({ rotulo, aoReenviar }: ReenviarEmProps) {
  const [liberadoEm, setLiberadoEm] = useState(() => Date.now() + ESPERA * 1000);
  const [restante, setRestante] = useState(ESPERA);
  const [enviando, setEnviando] = useState(false);

  useEffect(() => {
    const contar = () => {
      setRestante(Math.max(0, Math.ceil((liberadoEm - Date.now()) / 1000)));
    };
    contar();
    const relogio = setInterval(contar, 500);
    return () => {
      clearInterval(relogio);
    };
  }, [liberadoEm]);

  const reenviar = async () => {
    setEnviando(true);
    await aoReenviar();
    setEnviando(false);
    setLiberadoEm(Date.now() + ESPERA * 1000);
  };

  return (
    <Button
      variant="outline"
      size="lg"
      className="mt-1.5 w-full disabled:text-muted-foreground disabled:opacity-100"
      pendente={enviando}
      disabled={restante > 0}
      onClick={() => void reenviar()}
    >
      {restante > 0 ? <span className="font-mono text-sm">Reenviar em {emRelogio(restante)}</span> : rotulo}
    </Button>
  );
}
