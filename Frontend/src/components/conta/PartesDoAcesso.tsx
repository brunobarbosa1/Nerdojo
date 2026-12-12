import { cn } from 'cn';
import { CircleAlert, Info, Loader2, type LucideIcon } from 'lucide-react';
import { Link } from 'react-router';
import { Button } from '@/components/ui/button';

export function CabecalhoDoAcesso({
  titulo,
  icone: Icone,
  children,
}: {
  titulo: React.ReactNode;
  icone?: LucideIcon;
  children?: React.ReactNode;
}) {
  return (
    <div className="mb-1 flex flex-col gap-2.5">
      {Icone && <Icone size={24} strokeWidth={1.5} className="mb-1.5" aria-hidden />}
      <h1 className="text-[52px] leading-[1.05] font-light tracking-[-0.055em]">{titulo}</h1>
      {children && <p className="text-base leading-normal text-muted-foreground">{children}</p>}
    </div>
  );
}

export function TituloConfirmeSeuEmail() {
  return (
    <>
      Confirme seu <span className="whitespace-nowrap">e-mail</span>
    </>
  );
}

export function FormularioDeAcesso({ className, ...props }: React.ComponentProps<'form'>) {
  return <form method="post" noValidate className={cn('flex flex-col gap-[22px]', className)} {...props} />;
}

export function AlertaDeErro({ children }: { children: React.ReactNode }) {
  return (
    <div
      role="alert"
      className="flex items-center gap-2.5 rounded-lg border border-alert-border bg-alert px-3.5 py-[11px] text-sm font-medium text-alert-foreground"
    >
      <CircleAlert size={16} strokeWidth={1.5} className="shrink-0" aria-hidden />
      <span>{children}</span>
    </div>
  );
}

export function Aviso({ children }: { children: React.ReactNode }) {
  return (
    <div role="status" className="flex items-center gap-2.5 rounded-lg bg-muted px-3.5 py-3 text-sm">
      <Info size={16} strokeWidth={1.5} className="shrink-0" aria-hidden />
      <span>{children}</span>
    </div>
  );
}

export function BotaoDeEnvio({ enviando, children }: { enviando: boolean; children: React.ReactNode }) {
  return (
    <Button type="submit" size="lg" className="mt-1.5 w-full" disabled={enviando} aria-busy={enviando}>
      {enviando && <Loader2 size={16} strokeWidth={1.5} className="animate-spin" aria-hidden />}
      {children}
    </Button>
  );
}

export function BotaoDeLink({
  para,
  variant,
  children,
}: {
  para: string;
  variant?: 'default' | 'outline';
  children: React.ReactNode;
}) {
  return (
    <Button asChild size="lg" variant={variant} className="mt-1.5 w-full">
      <Link to={para}>{children}</Link>
    </Button>
  );
}

export function LinkSublinhado({ para, children }: { para: string; children: React.ReactNode }) {
  return (
    <Link
      to={para}
      className="rounded-xs text-foreground underline decoration-border-strong underline-offset-[3px] hover:decoration-foreground"
    >
      {children}
    </Link>
  );
}

export function LinhaDeApoio({ children }: { children: React.ReactNode }) {
  return <p className="text-center text-sm text-muted-foreground">{children}</p>;
}
