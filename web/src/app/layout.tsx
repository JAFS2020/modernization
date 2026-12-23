import type { Metadata, Viewport } from 'next';
import localFont from 'next/font/local';
import type { ReactNode } from 'react';
import './globals.css';

const archivo = localFont({
  src: './archivo.woff2',
  weight: '100 900',
  variable: '--font-archivo',
  declarations: [{ prop: 'font-stretch', value: '62% 125%' }],
});

export const metadata: Metadata = {
  title: 'Old system out | Jose Fretel',
  description:
    'A 2009 gradebook in Web Forms, replaced by .NET 10 and Next.js. Drag the curtain and compare them.',
  referrer: 'no-referrer',
};

export const viewport: Viewport = { themeColor: '#ffb8ad' };

export default function Layout({ children }: { readonly children: ReactNode }) {
  return (
    <html lang="en" className={archivo.variable}>
      <body>{children}</body>
    </html>
  );
}
