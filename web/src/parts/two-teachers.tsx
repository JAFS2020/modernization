'use client';

import { useState } from 'react';
import { openGradebook, overwrite, save } from '@/school/gradebook';
import { PRIMARY, SECONDARY, Section } from './section';

const FIRST = { teacher: 'Ana', score: 18 };
const SECOND = { teacher: 'Luis', score: 5 };
const START = openGradebook().rows[1]!;

type System = 'old' | 'new';

/** Both opened the page at 9:00. Ana saves first and Luis saves a moment later. */
function play(system: System) {
  const { enrollmentId, version } = START;
  const change = (score: number) => [{ enrollmentId, score, version }];
  if (system === 'old') {
    const book = [FIRST, SECOND].reduce(
      (current, { score }) => overwrite(current, new Map([[enrollmentId, score]])),
      openGradebook(),
    );
    return { score: scoreIn(book), isLost: true };
  }
  const first = save(openGradebook(), change(FIRST.score));
  const second = save(first.book, change(SECOND.score));
  return { score: scoreIn(second.book), isLost: second.answer.status !== 409 };
}

const scoreIn = (book: ReturnType<typeof openGradebook>) =>
  book.rows.find((row) => row.enrollmentId === START.enrollmentId)!.score;

export function TwoTeachers() {
  const [system, setSystem] = useState<System | null>(null);
  const result = system && play(system);

  return (
    <Section
      id="teachers"
      title="Two teachers. One grade."
      text={`${START.student} has a ${START.score}. Ana and Luis open the page at the same time. Ana gives an ${FIRST.score}. A second later, Luis gives a ${SECOND.score}.`}
    >
      <div className="flex flex-wrap gap-3">
        <button
          type="button"
          className={SECONDARY}
          aria-pressed={system === 'old'}
          onClick={() => setSystem('old')}
        >
          Save in the old one
        </button>
        <button
          type="button"
          className={PRIMARY}
          aria-pressed={system === 'new'}
          onClick={() => setSystem('new')}
        >
          Save in the new one
        </button>
      </div>
      <div
        aria-live="polite"
        className="border-ink mt-5 grid min-h-[190px] items-center gap-x-10 gap-y-3 border-4 bg-white p-6 sm:grid-cols-[auto_1fr]"
      >
        <p
          key={`score-${system}`}
          translate="no"
          className="text-[96px] leading-none font-black tabular-nums"
        >
          {result ? result.score : START.score}
        </p>
        <p key={`text-${system}`} className="max-w-[46ch] text-xl font-semibold">
          {!result && 'Who wins? Save it in each system.'}
          {result?.isLost && 'Ana’s grade is gone, and nobody told her.'}
          {result &&
            !result.isLost &&
            'Luis reads: “Someone saved before you.” He sees the 18 and decides. Nothing is lost.'}
        </p>
      </div>
    </Section>
  );
}
