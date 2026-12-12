import type { Coluna } from '@/lib/colunas';

const CONVITES: Record<Coluna, string> = {
  QueroAprender: 'Nada por aqui. Adicione o próximo assunto que quer aprender.',
  Estudando: 'Nada em estudo ainda. Arraste um cartão para cá quando começar.',
  Dominei: 'Suas conquistas aparecem aqui.',
};

export function ColunaVazia({ coluna }: { coluna: Coluna }) {
  return (
    <p className="rounded-[10px] border border-dashed border-border-strong px-5 py-7 text-center text-[13px] leading-normal text-muted-foreground md:rounded-lg">
      {CONVITES[coluna]}
    </p>
  );
}
