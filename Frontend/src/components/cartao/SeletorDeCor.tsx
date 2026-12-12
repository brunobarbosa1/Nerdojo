import { cn } from 'cn';
import { RadioGroup } from 'radix-ui';
import { CORES_DE_TAG, type CorDeTag } from '@/lib/coresDeTag';

interface SeletorDeCorProps {
  rotulo: string;
  cor: CorDeTag;
  foraDoTab?: boolean;
  aoEscolher: (cor: CorDeTag) => void;
}

export function SeletorDeCor({ rotulo, cor, foraDoTab = false, aoEscolher }: SeletorDeCorProps) {
  return (
    <RadioGroup.Root
      aria-label={rotulo}
      orientation="horizontal"
      value={cor}
      className="flex flex-wrap items-center gap-2 max-md:gap-0"
      onValueChange={(escolhida) => {
        aoEscolher(escolhida as CorDeTag);
      }}
    >
      {CORES_DE_TAG.map(({ id, nome }) => (
        <RadioGroup.Item
          key={id}
          value={id}
          aria-label={nome}
          {...(foraDoTab && { tabIndex: -1 })}
          className="group flex size-[22px] items-center justify-center rounded-full max-md:size-11"
        >
          <span
            className={cn('size-[22px] rounded-full', id === cor && 'shadow-chosen-color')}
            style={{ background: `var(--tag-${id}-dot)` }}
          />
        </RadioGroup.Item>
      ))}
    </RadioGroup.Root>
  );
}
