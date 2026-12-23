'use client';

import { useEffect, useRef, useState } from 'react';
import { type Gradebook, overwrite, parseScore } from '@/school/gradebook';

/** Long enough to feel the page go white, as it did then. */
const TRIP_MS = 900;

interface Props {
  readonly book: Gradebook;
  readonly isActive: boolean;
  readonly onSave: (book: Gradebook) => void;
  readonly onTrip: () => void;
}

const textsOf = (book: Gradebook) =>
  new Map(book.rows.map((row) => [row.enrollmentId, String(row.score)]));

/** Every button sends the whole form and waits for a whole new page. */
export function OldWindow({ book, isActive, onSave, onTrip }: Props) {
  const [texts, setTexts] = useState(() => textsOf(book));
  const [message, setMessage] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const trip = useRef<ReturnType<typeof setTimeout>>(undefined);
  useEffect(() => () => clearTimeout(trip.current), []);

  function save() {
    const scores = new Map([...texts].map(([id, text]) => [id, parseScore(text)]));
    const isValid = [...scores.values()].every((score) => score !== null);
    setIsLoading(true);
    trip.current = setTimeout(() => {
      setIsLoading(false);
      onTrip();
      if (!isValid) {
        setMessage('Scores go from 0 to 20. Nothing was saved.');
        return;
      }
      // It sends the seven scores, also the ones that nobody touched.
      const next = overwrite(book, scores as Map<number, number>);
      onSave(next);
      setTexts(textsOf(next));
      setMessage('Saved.');
    }, TRIP_MS);
  }

  return (
    <section
      aria-label="Old system"
      inert={!isActive}
      className="font-old bg-old flex min-h-[540px] flex-col text-[13px]"
    >
      <div className="bg-oldblue flex h-9 items-center gap-2 px-3 font-bold text-white">
        Gradebook - Grades.aspx
      </div>
      {isLoading ? (
        <div className="grow bg-white" />
      ) : (
        <div className="grow bg-[#eef1f6] p-4">
          <p className="text-oldblue mb-3 text-xl font-bold">Gradebook</p>
          <table className="w-full max-w-[420px] border-collapse bg-white">
            <thead>
              <tr>
                <th
                  scope="col"
                  className="bg-oldblue border border-[#aab4c8] px-2 py-1 text-left text-white"
                >
                  Student
                </th>
                <th
                  scope="col"
                  className="bg-oldblue w-20 border border-[#aab4c8] px-2 py-1 text-left text-white"
                >
                  Score
                </th>
              </tr>
            </thead>
            <tbody>
              {book.rows.map(({ enrollmentId, student }) => (
                <tr key={enrollmentId}>
                  <td className="border border-[#aab4c8] px-2 py-1">{student}</td>
                  <td className="border border-[#aab4c8] px-2 py-1">
                    <input
                      aria-label={`Score of ${student}`}
                      inputMode="decimal"
                      maxLength={4}
                      value={texts.get(enrollmentId) ?? ''}
                      onChange={(event) => {
                        const { value } = event.target;
                        setTexts((current) => new Map(current).set(enrollmentId, value));
                      }}
                      className="h-7 w-14 border-2 border-[#767676] bg-white px-1"
                    />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="mt-3 flex items-center gap-3">
            <button
              type="button"
              onClick={save}
              className="bg-old min-h-7 border-2 border-t-white border-r-[#6b6b6b] border-b-[#6b6b6b] border-l-white px-5"
            >
              Save
            </button>
          </div>
        </div>
      )}
      <p role="status" className="flex h-8 items-center border-t border-[#8a867c] px-3">
        {isLoading ? 'Waiting for the server...' : message || 'Done'}
      </p>
    </section>
  );
}
