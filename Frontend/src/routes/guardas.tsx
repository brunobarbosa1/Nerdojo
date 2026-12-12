import { Navigate, Outlet, useLocation } from 'react-router';
import type { Conta } from '@/api/contas';
import { useSessao } from '@/api/sessao';
import { Button } from '@/components/ui/button';
import { destinoDepoisDeEntrar, enderecoDeEntrada } from '@/lib/rotas';

export function RotaProtegida({ children }: { children: (conta: Conta) => React.ReactNode }) {
  const { data: contaAtual, isError, refetch } = useSessao();
  const endereco = useLocation();

  if (contaAtual) {
    return children(contaAtual);
  }
  if (contaAtual === null) {
    return <Navigate to={enderecoDeEntrada(endereco)} replace />;
  }
  if (isError) {
    return (
      <main className="flex min-h-dvh flex-col items-center justify-center gap-4 p-6 text-center text-sm">
        <p>Não foi possível carregar o seu quadro.</p>
        <Button variant="outline" onClick={() => void refetch()}>
          Tentar de novo
        </Button>
      </main>
    );
  }
  return null;
}

export function RotaDeVisitante() {
  const { data: contaAtual, isPending } = useSessao();
  const { search } = useLocation();

  if (isPending) {
    return null;
  }
  return contaAtual ? <Navigate to={destinoDepoisDeEntrar(search)} replace /> : <Outlet />;
}
