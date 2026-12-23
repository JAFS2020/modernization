import type { NextConfig } from 'next';

const config: NextConfig = {
  // Plain files: there is no server to attack, and GitHub Pages serves them for free.
  output: 'export',
  basePath: '/modernization',
  trailingSlash: true,
  reactStrictMode: true,
  poweredByHeader: false,
};

export default config;
