/** Runs the script of the old page with the least jQuery that it needs. */
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import vm from 'node:vm';

function openPage() {
  const answers = [];
  const element = new Proxy(() => element, {
    get: (_, name) => (name === 'get' ? () => [] : () => element),
  });
  const jQuery = Object.assign(() => element, {
    getJSON: () => new Promise((resolve) => answers.push(resolve)),
  });
  const window = {};
  vm.runInNewContext(readFileSync(new URL('School.Legacy/Scripts/grades.js', import.meta.url), 'utf8'), {
    window,
    jQuery,
  });
  return { search: window.gradebook.search, answers };
}

test('a slow answer does not replace a newer one', async () => {
  const { search, answers } = openPage();
  const [first, second] = [search(1, 'a'), search(1, 'ada')];
  answers[1](['Ada']);
  answers[0](['Ada', 'Carla']);
  assert.deepEqual(await second, ['Ada']);
  assert.equal(await first, null);
});
