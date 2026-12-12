export function NerdojoMark({ className }: { className?: string }) {
  return (
    <svg className={className} viewBox="0 0 24 24" fill="currentColor" aria-hidden>
      <rect x="0.5" y="5.25" width="8.25" height="6" rx="1" />
      <rect x="15.25" y="5.25" width="8.25" height="6" rx="1" />
      <rect x="10.25" y="5.25" width="3.5" height="6.5" rx="0.6" />
      <path d="M9.6 13.25h3.5l1.6 7.5h-3.5z" />
      <path d="M14.1 13.25h3.4l3.3 6.5h-3.5z" />
    </svg>
  );
}
