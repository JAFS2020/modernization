'use client';

import { useState } from 'react';
import { type Gradebook, parseScore, save } from '@/school/gradebook';

interface Props {
  readonly book: Gradebook;
  readonly isActive: boolean;
  readonly onSave: (book: Gradebook) => void;
}

/** Saves one score when the teacher leaves it. Nothing else moves. */
export function NewWindow({ book, isActive, onSave }: Props) {
  const [message, setMessage] = useState({
    text: 'Change a score. There is no save button.',
    isBad: false,
  });

  function keep(enrollmentId: number, text: string) {
    const row = book.rows.find((known) => known.enrollmentId === enrollmentId);
    if (!row || text === String(row.score)) return;
    const score = parseScore(text);
    if (score === null) {
      setMessage({ text: `${row.student}: type a score from 0 to 20.`, isBad: true });
      return;
    }
    const { book: next, answer } = save(book, [{ enrollmentId, score, version: row.version }]);
    if (answer.status !== 200) {
      setMessage({ text: 'It was not saved. Try again.', isBad: true });
      return;
    }
    onSave(next);
    setMessage({ text: `${row.student}: ${score} saved.`, isBad: false });
  }

  return (
    <section
      aria-label="New system"
      inert={!isActive}
      className="flex h-full flex-col items-end bg-white pl-4 sm:pl-0"
    >
      <div className="bg-blue flex h-14 w-full items-center justify-end px-5 text-xl font-black text-white">
        Gradebook
      </div>
      <ul className="w-full max-w-[420px] grow px-5 pt-3">
        {book.rows.map(({ enrollmentId, student, score }) => (
          <li
            key={enrollmentId}
            className="flex min-h-14 items-center justify-between gap-3 border-b-2 border-[#e4e2dc]"
          >
            <span className="font-semibold">{student}</span>
            <input
              // A new score from the other side replaces what this box shows.
              key={score}
              aria-label={`Score of ${student}`}
              inputMode="decimal"
              maxLength={4}
              defaultValue={score}
              onBlur={(event) => keep(enrollmentId, event.target.value)}
              onKeyDown={(event) => event.key === 'Enter' && event.currentTarget.blur()}
              className="border-ink focus:bg-sun h-11 w-16 border-2 text-center text-lg font-bold tabular-nums"
            />
          </li>
        ))}
      </ul>
      <p
        role="status"
        className={`min-h-14 w-full max-w-[420px] px-5 pt-3 font-semibold ${message.isBad ? 'text-bad' : 'text-good'}`}
      >
        <span key={message.text}>{message.text}</span>
      </p>
    </section>
  );
}
