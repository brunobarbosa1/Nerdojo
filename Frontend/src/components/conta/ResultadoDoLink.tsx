import { CircleAlert, CircleCheck } from 'lucide-react';
import { BotaoDeLink, CabecalhoDoAcesso } from './PartesDoAcesso';

export function LinkInvalido({ rotulo, para }: { rotulo: string; para: string }) {
  return (
    <div className="flex flex-col gap-[22px]">
      <CabecalhoDoAcesso icone={CircleAlert} titulo="Link inválido ou vencido" />
      <BotaoDeLink para={para}>{rotulo}</BotaoDeLink>
    </div>
  );
}

export function LinkUsadoComSucesso({ titulo, children }: { titulo: string; children: React.ReactNode }) {
  return (
    <div className="flex flex-col gap-[22px]">
      <CabecalhoDoAcesso icone={CircleCheck} titulo={titulo}>
        {children}
      </CabecalhoDoAcesso>
      <BotaoDeLink para="/entrar">Entrar</BotaoDeLink>
    </div>
  );
}
