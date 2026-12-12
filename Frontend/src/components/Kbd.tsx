export function Kbd({ children }: { children: React.ReactNode }) {
  return (
    <kbd className="inline-flex h-[18px] min-w-[18px] items-center justify-center rounded-sm border border-b-2 border-border bg-card px-[5px] font-mono text-[11px] leading-none text-muted-foreground">
      {children}
    </kbd>
  );
}
