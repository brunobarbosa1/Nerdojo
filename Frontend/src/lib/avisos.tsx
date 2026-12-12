import { CircleAlert, CircleCheck, X } from 'lucide-react';
import { toast } from 'sonner';

function mostrar(texto: string, icone: React.ReactNode) {
  const conteudo = (id: string | number) => (
    <div className="flex w-full items-start gap-2.5 rounded-[10px] border border-border bg-card py-3.5 pr-3.5 pl-4 text-foreground shadow-floating">
      <span className="mt-px shrink-0">{icone}</span>
      <span className="flex-1 text-sm leading-[1.45]">{texto}</span>
      <button
        type="button"
        aria-label="Fechar aviso"
        className="relative flex size-6 shrink-0 max-md:after:absolute max-md:after:-inset-2.5 items-center justify-center rounded-md text-muted-foreground hover:bg-muted hover:text-foreground"
        onClick={() => toast.dismiss(id)}
      >
        <X size={14} strokeWidth={1.5} aria-hidden />
      </button>
    </div>
  );
  toast.custom(conteudo, { id: texto });
}

export const avisarErro = (texto: string) => {
  mostrar(texto, <CircleAlert size={18} strokeWidth={1.5} className="text-destructive" aria-hidden />);
};

export const avisarSucesso = (texto: string) => {
  mostrar(texto, <CircleCheck size={18} strokeWidth={1.5} aria-hidden />);
};
