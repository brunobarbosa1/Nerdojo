import { Button } from '@/components/ui/button';

export function FalhaInesperada() {
  return (
    <main role="alert" className="flex min-h-dvh flex-col items-center justify-center gap-4 p-6 text-center text-sm">
      <p>Não foi possível abrir esta tela.</p>
      <Button
        variant="outline"
        className="max-md:h-11"
        onClick={() => {
          window.location.reload();
        }}
      >
        Recarregar
      </Button>
    </main>
  );
}
