import type { ReactNode } from 'react';

interface Props {
  readonly id: string;
  readonly title: string;
  readonly text: string;
  readonly children: ReactNode;
}

export function Section({ id, title, text, children }: Props) {
  return (
    <section aria-labelledby={id} className="mt-20 sm:mt-28">
      <h2 id={id} className="max-w-[18ch] text-[clamp(30px,5vw,56px)] leading-[0.98]">
        {title}
      </h2>
      <p className="mt-3 max-w-[60ch] text-lg">{text}</p>
      <div className="mt-7">{children}</div>
    </section>
  );
}

const BUTTON =
  'min-h-12 border-2 border-ink px-5 font-bold disabled:cursor-default disabled:opacity-60';
export const PRIMARY = `${BUTTON} bg-blue text-white hover:bg-deep`;
export const SECONDARY = `${BUTTON} bg-white hover:bg-sun`;
