import { NerdojoMark } from './NerdojoMark';

export function NerdojoLogo() {
  return (
    <span className="flex items-center gap-2.5">
      <NerdojoMark className="size-6" />
      <span className="text-[17px] font-semibold tracking-[-0.035em]">Nerdojo</span>
    </span>
  );
}
