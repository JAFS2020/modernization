'use client';

import { useState } from 'react';
import { BUG } from '@/school/lessons';
import { Section } from './section';

export function FindTheBug() {
  const [picked, setPicked] = useState<number | null>(null);
  const isFound = picked === BUG.guilty;

  return (
    <Section
      id="bug"
      title="AI wrote this. Find the bug."
      text="It accepts grades from 0 to 20. One line also accepts a 20.1. Pick it."
    >
      <div className="grid gap-5 lg:grid-cols-[1.4fr_1fr]">
        <ol className="bg-ink overflow-x-auto p-3 sm:p-5" aria-label="Code in C#">
          {BUG.lines.map((line, index) => (
            <li key={line}>
              <button
                type="button"
                translate="no"
                aria-pressed={picked === index}
                onClick={() => setPicked(index)}
                className="font-code hover:bg-deep aria-pressed:bg-sun aria-pressed:text-ink min-h-11 w-full px-3 text-left text-[15px] whitespace-pre-wrap text-white outline-white"
              >
                {line}
              </button>
            </li>
          ))}
        </ol>
        <div aria-live="polite" className="border-ink border-4 bg-white p-6">
          <div key={String(picked)}>
            {picked === null && (
              <p className="text-xl font-semibold">It is one line. It looks innocent.</p>
            )}
            {picked !== null && !isFound && (
              <p className="text-xl font-semibold">That one is fine. Look for the limits.</p>
            )}
            {isFound && (
              <>
                <p className="text-xl font-bold">Found it.</p>
                <p className="mt-2">
                  The limits are whole numbers, so .NET rounds 20.1 to 20 before it compares. A test
                  sent a 20.1 and stopped it. The answer:
                </p>
                <code translate="no" className="font-code mt-3 block text-[15px]">
                  [Range(typeof(decimal), &quot;0&quot;, &quot;20&quot;)]
                </code>
              </>
            )}
          </div>
        </div>
      </div>
    </Section>
  );
}
