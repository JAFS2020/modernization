import { describe, expect, it } from 'vitest';
import { openGradebook, overwrite, parseScore, save } from './gradebook';

const change = (enrollmentId: number, score: number, version = '1') => ({
  enrollmentId,
  score,
  version,
});

describe('the new gradebook', () => {
  it('saves only the changed scores', () => {
    const { book, answer } = save(openGradebook(), [change(1, 17.5)]);
    expect(answer).toMatchObject({ status: 200, body: [{ enrollmentId: 1, score: 17.5 }] });
    expect(book.rows.slice(1)).toEqual(openGradebook().rows.slice(1));
  });

  it('does not let two teachers erase each other', () => {
    const first = save(openGradebook(), [change(1, 18)]);
    const second = save(first.book, [change(1, 5)]);
    expect(second.answer.status).toBe(409);
    expect(second.book.rows[0]?.score).toBe(18);
  });

  it('saves all the scores or none', () => {
    const { book, answer } = save(openGradebook(), [change(1, 3), change(2, 3, 'old')]);
    expect(answer.status).toBe(409);
    expect(book).toEqual(openGradebook());
  });

  it.each([
    [[change(1, 20.1)], 400],
    [[change(1, -1)], 400],
    [[], 400],
    [[change(99, 10)], 404],
  ])('rejects %j', (changes, status) => {
    expect(save(openGradebook(), changes).answer.status).toBe(status);
  });
});

describe('the old gradebook', () => {
  it('erases the work of the first teacher without a word', () => {
    const first = overwrite(openGradebook(), new Map([[1, 18]]));
    expect(overwrite(first, new Map([[1, 5]])).rows[0]?.score).toBe(5);
  });
});

it.each([
  ['20', 20],
  ['0', 0],
  ['12.5', 12.5],
  ['20.1', null],
  ['-1', null],
  ['12.55', null],
  ['', null],
  ['ten', null],
])('reads the score "%s"', (text, expected) => {
  expect(parseScore(text)).toBe(expected);
});
