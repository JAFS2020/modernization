/** Puts the site under /modernization, like GitHub Pages does. */
import { cpSync, rmSync } from 'node:fs';

rmSync('dist', { recursive: true, force: true });
cpSync('out', 'dist/modernization', { recursive: true });
