import { QueryClientProvider } from '@tanstack/react-query';
import { ThemeProvider } from 'next-themes';
import { createBrowserRouter, Navigate, RouterProvider } from 'react-router';
import { criarCliente } from '@/api/sessao';
import { Toaster } from '@/components/ui/sonner';
import { ConfirmarEmail } from '@/routes/ConfirmarEmail';
import { ConfirmeSeuEmail } from '@/routes/ConfirmeSeuEmail';
import { CriarConta } from '@/routes/CriarConta';
import { Entrar } from '@/routes/Entrar';
import { EsqueciASenha } from '@/routes/EsqueciASenha';
import { RotaDeVisitante, RotaProtegida } from '@/routes/guardas';
import { QuadroPage } from '@/routes/QuadroPage';
import { RedefinirSenha } from '@/routes/RedefinirSenha';
import { ReenviarConfirmacao } from '@/routes/ReenviarConfirmacao';

const cliente = criarCliente();

const rotas = createBrowserRouter([
  { path: '/', element: <RotaProtegida>{(conta) => <QuadroPage key={conta.id} conta={conta} />}</RotaProtegida> },
  {
    element: <RotaDeVisitante />,
    children: [
      { path: '/entrar', element: <Entrar /> },
      { path: '/criar-conta', element: <CriarConta /> },
      { path: '/confirme-seu-email', element: <ConfirmeSeuEmail /> },
    ],
  },
  { path: '/confirmar-email', element: <ConfirmarEmail /> },
  { path: '/confirmar-email/reenviar', element: <ReenviarConfirmacao /> },
  { path: '/esqueci-a-senha', element: <EsqueciASenha /> },
  { path: '/redefinir-senha', element: <RedefinirSenha /> },
  { path: '*', element: <Navigate to="/" replace /> },
]);

export function App() {
  return (
    <ThemeProvider attribute="class" defaultTheme="system" enableSystem scriptProps={{ type: 'application/json' }}>
      <QueryClientProvider client={cliente}>
        <RouterProvider router={rotas} />
        <Toaster />
      </QueryClientProvider>
    </ThemeProvider>
  );
}
