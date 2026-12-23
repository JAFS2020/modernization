import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  forbidOnly: !!process.env.CI,
  reporter: 'list',
  use: { baseURL: 'http://localhost:4500/modernization/' },
  projects: [
    { name: 'desktop', use: { ...devices['Desktop Chrome'], channel: 'chrome' } },
    {
      name: 'mobile',
      use: {
        ...devices['Pixel 7'],
        channel: 'chrome',
        viewport: { width: 360, height: 780 },
      },
    },
  ],
  webServer: {
    command: 'npx sirv dist --port 4500 --quiet',
    url: 'http://localhost:4500/modernization/',
    reuseExistingServer: false,
  },
});
