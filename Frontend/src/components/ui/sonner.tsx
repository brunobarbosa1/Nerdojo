import { useTheme } from 'next-themes';
import { Toaster as Sonner, type ToasterProps } from 'sonner';

function Toaster(props: ToasterProps) {
  const { resolvedTheme } = useTheme();

  return (
    <Sonner
      theme={resolvedTheme === 'dark' ? 'dark' : 'light'}
      position="bottom-right"
      duration={6000}
      offset={{ right: 32, bottom: 64 }}
      mobileOffset={16}
      containerAriaLabel="Avisos"
      style={{ '--width': '380px' } as React.CSSProperties}
      {...props}
    />
  );
}

export { Toaster };
