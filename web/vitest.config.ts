import { defineConfig } from 'vitest/config';

// The browser tests of e2e belong to Playwright.
export default defineConfig({ test: { include: ['src/**/*.test.{ts,tsx}'] } });
