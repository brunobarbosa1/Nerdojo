import { Eye, EyeOff } from 'lucide-react';
import { useId, useState } from 'react';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';

interface CampoProps extends React.ComponentProps<typeof Input> {
  rotulo: string;
  erro?: string;
  dica?: string;
  aoLadoDoRotulo?: React.ReactNode;
  dentroDoCampo?: React.ReactNode;
}

export function Campo({ rotulo, erro, dica, aoLadoDoRotulo, dentroDoCampo, ...props }: CampoProps) {
  const id = useId();
  const idDoErro = `${id}-erro`;
  const idDaDica = `${id}-dica`;
  const descricao = [dica && idDaDica, erro && idDoErro].filter(Boolean).join(' ');

  return (
    <div className="relative flex flex-col gap-2">
      <div className="flex items-baseline justify-between">
        <Label htmlFor={id}>{rotulo}</Label>
        {dica && (
          <span id={idDaDica} className="font-mono text-xs text-muted-foreground">
            {dica}
          </span>
        )}
      </div>
      <div className="relative">
        <Input id={id} aria-invalid={erro ? true : undefined} aria-describedby={descricao || undefined} {...props} />
        {dentroDoCampo}
      </div>
      {aoLadoDoRotulo && <div className="absolute top-px right-0 flex">{aoLadoDoRotulo}</div>}
      {erro && (
        <p id={idDoErro} className="text-[13px] leading-[1.4] text-destructive">
          {erro}
        </p>
      )}
    </div>
  );
}

export function CampoDeSenha(props: CampoProps) {
  const [visivel, setVisivel] = useState(false);
  const Icone = visivel ? EyeOff : Eye;

  return (
    <Campo
      {...props}
      type={visivel ? 'text' : 'password'}
      spellCheck={false}
      autoCapitalize="none"
      autoCorrect="off"
      className="pr-11"
      dentroDoCampo={
        <button
          type="button"
          aria-label={visivel ? 'Ocultar senha' : 'Mostrar senha'}
          className="absolute top-1 right-1 flex size-9 items-center max-md:top-0 max-md:right-0 max-md:size-11 justify-center rounded-md text-muted-foreground hover:text-foreground"
          onClick={() => {
            setVisivel(!visivel);
          }}
        >
          <Icone size={17} strokeWidth={1.5} aria-hidden />
        </button>
      }
    />
  );
}
