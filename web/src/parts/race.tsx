'use client';

import { useState } from 'react';
import { FIXES, type Fix } from '@/school/lessons';
import { MEASURES } from '@/school/measures';
import { PRIMARY, Section } from './section';

const SLOW_MOTION = 4;
const { report } = MEASURES;

const LANES = [
  {
    name: 'Old report',
    pages: report.readsBefore,
    time: report.millisecondsBefore,
    style: 'fill-[#8f8b84]',
  },
  {
    name: 'New report',
    pages: report.readsAfter,
    time: report.millisecondsAfter,
    style: 'fill-blue',
  },
];

const LONGEST = Math.max(...LANES.map(({ time }) => time));

export function Race() {
  const [run, setRun] = useState(0);
  const [fix, setFix] = useState<Fix>(FIXES[0]!);
  const times = Math.round(report.millisecondsBefore / report.millisecondsAfter);

  return (
    <Section
      id="race"
      title={`Same answer, ${times} times faster.`}
      text="A report over 600,000 marks, in a real SQL Server. Five problems made it slow."
    >
      <div className="border-ink border-4 bg-white p-5 sm:p-7">
        <button type="button" className={PRIMARY} onClick={() => setRun((count) => count + 1)}>
          Run both
        </button>
        <span className="ml-4 inline-block py-2">In slow motion, {SLOW_MOTION} times slower.</span>
        <dl className="mt-6 grid gap-5">
          {LANES.map(({ name, pages, time, style }) => (
            <div key={name}>
              <dt className="font-bold">{name}</dt>
              <dd>
                {/* The length is the time, so both bars grow at the same speed. */}
                <svg
                  aria-hidden
                  preserveAspectRatio="none"
                  viewBox={`0 0 ${LONGEST} 1`}
                  className="my-1.5 h-9 w-full bg-[#eceae4]"
                >
                  <rect
                    key={run}
                    width={time}
                    height={1}
                    className={`lane ${style} ${run > 0 ? 'is-running' : ''}`}
                    style={
                      run > 0
                        ? {
                            ['--time' as string]: `${time * SLOW_MOTION}ms`,
                          }
                        : undefined
                    }
                  />
                </svg>
                <span translate="no">{time} ms</span>, {pages.toLocaleString('en-US')} pages read
              </dd>
            </div>
          ))}
        </dl>
      </div>
      <div className="mt-5 grid gap-5 lg:grid-cols-[1fr_2fr]">
        <div
          role="group"
          aria-label="What was fixed"
          className="flex flex-wrap content-start gap-2.5 lg:flex-col"
        >
          {FIXES.map((option) => (
            <button
              key={option.name}
              type="button"
              aria-pressed={option === fix}
              onClick={() => setFix(option)}
              className="border-ink hover:bg-sun aria-pressed:bg-ink min-h-12 border-2 bg-white px-4 text-left font-bold aria-pressed:text-white"
            >
              {option.name}
            </button>
          ))}
        </div>
        <div aria-live="polite" className="bg-ink p-5 text-white sm:p-7">
          <div key={fix.name}>
            <p className="text-xl font-bold">{fix.why}</p>
            <div className="mt-5 grid gap-5 sm:grid-cols-2">
              <Code label="Before" text={fix.before} style="border-[#ff9d94]" />
              <Code label="After" text={fix.after} style="border-[#9be8b2]" />
            </div>
          </div>
        </div>
      </div>
    </Section>
  );
}

function Code({
  label,
  text,
  style,
}: {
  readonly label: string;
  readonly text: string;
  readonly style: string;
}) {
  return (
    <div className={`border-l-4 pl-4 ${style}`}>
      <p className="font-semibold">{label}</p>
      <pre translate="no" className="font-code mt-1 text-[15px] whitespace-pre-wrap">
        {text}
      </pre>
    </div>
  );
}
