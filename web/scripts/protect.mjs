/**
 * Next.js writes small inline scripts. Instead of allowing any inline script, this adds a
 * content policy with the hash of each one, so only these can run.
 */
import { createHash } from 'node:crypto';
import { globSync, readFileSync, writeFileSync } from 'node:fs';

for (const file of globSync('out/**/*.html')) {
  const html = readFileSync(file, 'utf8');
  const hashes = [...html.matchAll(/<script(?![^>]*\ssrc=)[^>]*>([\s\S]*?)<\/script>/g)].map(
    ([, code]) => `'sha256-${createHash('sha256').update(code).digest('base64')}'`,
  );
  const policy = [
    "default-src 'none'",
    `script-src 'self' ${[...new Set(hashes)].join(' ')}`,
    "style-src 'self'",
    "font-src 'self'",
    "img-src 'self'",
    "connect-src 'self'",
    "base-uri 'none'",
    "form-action 'none'",
  ].join('; ');
  writeFileSync(
    file,
    html.replace(
      '<head>',
      `<head><meta http-equiv="Content-Security-Policy" content="${policy}"/>`,
    ),
  );
}
