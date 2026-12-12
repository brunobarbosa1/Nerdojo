import { Dialog, DialogCloseButton, DialogContent, DialogTitle } from '@/components/ui/dialog';
import { Kbd } from './Kbd';

const ATALHOS = [
  { teclas: ['N'], acao: 'Abre um novo cartão em “Quero aprender”' },
  { teclas: ['F'], acao: 'Abre o filtro' },
  { teclas: ['?'], acao: 'Abre esta lista de atalhos' },
  { teclas: ['Esc'], acao: 'Fecha o que estiver aberto' },
  { teclas: ['Espaço', '←', '→', '↑', '↓'], acao: 'Pega e move um cartão' },
];

interface DialogoDeAtalhosProps {
  aberto: boolean;
  aoMudar: (aberto: boolean) => void;
  aoDevolverFoco: () => void;
}

export function DialogoDeAtalhos({ aberto, aoMudar, aoDevolverFoco }: DialogoDeAtalhosProps) {
  return (
    <Dialog open={aberto} onOpenChange={aoMudar}>
      <DialogContent
        className="sm:max-w-[440px]"
        aria-describedby={undefined}
        onCloseAutoFocus={(evento) => {
          evento.preventDefault();
          aoDevolverFoco();
        }}
      >
        <div className="flex items-center justify-between py-5 pr-4 pl-6">
          <DialogTitle>Atalhos</DialogTitle>
          <DialogCloseButton />
        </div>
        <dl className="flex flex-col px-6 pb-4 text-[13px]">
          {ATALHOS.map(({ teclas, acao }) => (
            <div key={acao} className="flex min-h-10 items-center justify-between gap-4 border-t border-border py-2">
              <dt className="order-2 flex shrink-0 gap-1">
                {teclas.map((tecla) => (
                  <Kbd key={tecla}>{tecla}</Kbd>
                ))}
              </dt>
              <dd>{acao}</dd>
            </div>
          ))}
        </dl>
      </DialogContent>
    </Dialog>
  );
}
