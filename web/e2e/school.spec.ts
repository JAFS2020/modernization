import AxeBuilder from '@axe-core/playwright';
import { expect, type Page, test } from '@playwright/test';

const problems = new WeakMap<Page, string[]>();

test.beforeEach(async ({ page, baseURL }) => {
  const found: string[] = [];
  problems.set(page, found);
  page.on('pageerror', (error) => found.push(error.message));
  page.on('console', (message) => message.type() === 'error' && found.push(message.text()));
  page.on('request', (request) => {
    const address = request.url();
    if (!address.startsWith(new URL(baseURL!).origin)) found.push(`Outside: ${address}`);
  });
  await page.goto('./');
  // Before React takes over, the page is only a picture.
  await page.waitForFunction(() =>
    Object.keys(document.querySelector('input[type=range]')!).some((key) =>
      key.startsWith('__reactProps'),
    ),
  );
});
test.afterEach(({ page }) => expect(problems.get(page)).toEqual([]));

const curtain = (page: Page) => page.getByRole('slider');
const oldPage = (page: Page) => page.getByRole('region', { name: 'Old system' });
const newPage = (page: Page) => page.getByRole('region', { name: 'New system' });

test('the curtain changes which system can be used', async ({ page }) => {
  await curtain(page).fill('100');
  await expect(newPage(page)).toHaveAttribute('inert');
  await expect(oldPage(page)).not.toHaveAttribute('inert');
  await curtain(page).fill('0');
  await expect(oldPage(page)).toHaveAttribute('inert');
  await expect(newPage(page)).not.toHaveAttribute('inert');
});

test('the curtain can be dragged', async ({ page }) => {
  await curtain(page).scrollIntoViewIfNeeded();
  const box = (await curtain(page).boundingBox())!;
  const y = box.y + box.height / 2;
  await page.mouse.move(box.x + box.width / 2, y);
  await page.mouse.down();
  await page.mouse.move(box.x + box.width * 0.2, y, { steps: 5 });
  await page.mouse.up();
  expect(Number(await curtain(page).inputValue())).toBeLessThan(35);
});

test('the new page saves one score and the old one shows it', async ({ page }) => {
  await curtain(page).fill('0');
  const score = newPage(page).getByLabel('Score of Ada Rivas');
  await score.fill('19');
  await score.press('Enter');
  await expect(newPage(page).getByRole('status')).toHaveText('Ada Rivas: 19 saved.');
  await expect(page.locator('dl').first()).toContainText('160 bytes');
});

test('the old page sends everything and goes white', async ({ page }) => {
  await curtain(page).fill('100');
  await oldPage(page).getByLabel('Score of Bruno Soto').fill('11');
  await oldPage(page).getByRole('button', { name: 'Save' }).click();
  await expect(oldPage(page).getByRole('status')).toHaveText('Waiting for the server...');
  await expect(oldPage(page).getByRole('table')).toHaveCount(0);
  await expect(oldPage(page).getByRole('status')).toHaveText('Saved.');
  await expect(page.locator('dl').first()).toContainText('22 KB');
});

for (const [side, position] of [
  ['old', '100'],
  ['new', '0'],
] as const) {
  test(`a score out of the scale is rejected in the ${side} page`, async ({ page }) => {
    await curtain(page).fill(position);
    const system = side === 'old' ? oldPage(page) : newPage(page);
    await system.getByLabel('Score of Ada Rivas').fill('20.1');
    if (side === 'old') await system.getByRole('button', { name: 'Save' }).click();
    else await system.getByLabel('Score of Ada Rivas').press('Enter');
    await expect(system.getByRole('status')).toContainText(/from 0 to 20/);
    await expect(page.locator('dl').first()).not.toContainText('160 bytes');
  });
}

test('two teachers: the old system loses a grade and the new one does not', async ({ page }) => {
  const section = page.getByRole('region', { name: 'Two teachers. One grade.' });
  await section.getByRole('button', { name: 'Save in the old one' }).click();
  await expect(section).toContainText('grade is gone');
  await section.getByRole('button', { name: 'Save in the new one' }).click();
  await expect(section).toContainText('Someone saved before you');
});

test('the report shows each fix', async ({ page }) => {
  await page.getByRole('button', { name: 'Run both' }).click();
  await expect(page.locator('.lane.is-running')).toHaveCount(2);
  await page.getByRole('button', { name: 'No cursor' }).click();
  await expect(page.locator('#race').locator('..')).toContainText('It asked twenty times');
});

test('the bug can be found', async ({ page }) => {
  const section = page.getByRole('region', { name: /Find the bug/ });
  await section.getByRole('button', { name: /EnrollmentId/ }).click();
  await expect(section).toContainText('That one is fine');
  await section.getByRole('button', { name: /Range/ }).click();
  await expect(section).toContainText('Found it');
});

test('it works after the browser translates the page', async ({ page }) => {
  const translate = () =>
    page.evaluate(() => {
      const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
      const texts: Text[] = [];
      while (walker.nextNode()) {
        const text = walker.currentNode as Text;
        const isKept = text.parentElement?.closest('[translate=no], script, style');
        if (text.data.trim() && !isKept) texts.push(text);
      }
      for (const text of texts) {
        const font = document.createElement('font');
        font.textContent = text.data;
        text.replaceWith(font);
      }
    });
  await translate();
  await curtain(page).fill('100');
  await oldPage(page).getByRole('button', { name: 'Save' }).click();
  await expect(oldPage(page).getByRole('status')).toHaveText('Saved.');
  await page.getByRole('button', { name: 'Statistics' }).click();
  await translate();
  await page.getByRole('button', { name: 'Same type' }).click();
  const section = page.getByRole('region', { name: 'Two teachers. One grade.' });
  await section.getByRole('button', { name: 'Save in the old one' }).click();
  await translate();
  await section.getByRole('button', { name: 'Save in the new one' }).click();
  await expect(section).toContainText('Someone saved before you');
});

for (const position of ['0', '50', '100']) {
  test(`meets WCAG 2.2 AA and fits with the curtain at ${position}`, async ({ page }, info) => {
    await curtain(page).fill(position);
    const { violations } = await new AxeBuilder({ page })
      .withTags(['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa', 'best-practice'])
      .analyze();
    expect(
      violations.map(({ id, nodes }) => `${id}: ${nodes.map(({ target }) => target)}`),
    ).toEqual([]);
    expect(
      await page.evaluate(() => document.documentElement.scrollWidth - innerWidth),
    ).toBeLessThanOrEqual(0);
    await page.screenshot({
      path: `test-results/look/${info.project.name}-${position}.png`,
      fullPage: true,
    });
  });
}
