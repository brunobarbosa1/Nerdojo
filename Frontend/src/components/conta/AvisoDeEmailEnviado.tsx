import { MailCheck } from 'lucide-react';
import { useState } from 'react';
import { mensagemDaFalha } from '@/lib/falhas';
import { AlertaDeErro, CabecalhoDoAcesso } from './PartesDoAcesso';
import { ReenviarEm } from './ReenviarEm';

interface AvisoDeEmailEnviadoProps {
  titulo: React.ReactNode;
  texto: React.ReactNode;
  rotuloDoReenvio: string;
  aoReenviar: () => Promise<void>;
  children: React.ReactNode;
}

export function AvisoDeEmailEnviado({
  titulo,
  texto,
  rotuloDoReenvio,
  aoReenviar,
  children,
}: AvisoDeEmailEnviadoProps) {
  const [falha, setFalha] = useState<string>();

  const reenviar = async () => {
    setFalha(undefined);
    try {
      await aoReenviar();
    } catch (erro) {
      setFalha(mensagemDaFalha(erro));
    }
  };

  return (
    <div className="flex flex-col gap-[22px]">
      <CabecalhoDoAcesso icone={MailCheck} titulo={titulo}>
        {texto}
      </CabecalhoDoAcesso>
      {falha && <AlertaDeErro>{falha}</AlertaDeErro>}
      <ReenviarEm rotulo={rotuloDoReenvio} aoReenviar={reenviar} />
      {children}
    </div>
  );
}
