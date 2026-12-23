'use client';

import { useState } from 'react';
import { formatBytes, MEASURES } from '@/school/measures';
import { openGradebook } from '@/school/gradebook';
import { NewWindow } from './new-window';
import { OldWindow } from './old-window';

const HALF = 50;

export function Curtain() {
  const [book, setBook] = useState(openGradebook);
  /** How much of the old window is visible. Null until the visitor moves the handle. */
  const [cut, setCut] = useState<number | null>(null);
  const [moved, setMoved] = useState({ old: 0, new: 0 });
  const isOldInFront = (cut ?? HALF) >= HALF;

  return (
    <div className="curtain" style={cut === null ? undefined : { ['--cut' as string]: `${cut}%` }}>
      <div className="border-ink relative overflow-hidden border-4 shadow-[10px_12px_0_#161616]">
        <OldWindow
          book={book}
          isActive={isOldInFront}
          onSave={setBook}
          onTrip={() => setMoved((sum) => ({ ...sum, old: sum.old + MEASURES.oldBytes }))}
        />
        <div className="curtain-new absolute inset-0">
          <NewWindow
            book={book}
            isActive={!isOldInFront}
            onSave={(next) => {
              setBook(next);
              setMoved((sum) => ({ ...sum, new: sum.new + MEASURES.newBytes }));
            }}
          />
        </div>
        <div
          aria-hidden
          className="curtain-rail bg-ink pointer-events-none absolute inset-y-0 w-1.5 -translate-x-1/2"
        >
          <span className="curtain-grip bg-sun border-ink absolute top-1/2 left-1/2 grid h-[84px] w-11 -translate-1/2 place-items-center border-4 text-xl font-black">
            <svg viewBox="0 0 24 24" className="w-7 fill-none stroke-current stroke-3">
              <path d="M9 6l-6 6 6 6M15 6l6 6-6 6" />
            </svg>
          </span>
        </div>
        <input
          type="range"
          aria-label="Curtain between the new system and the old one"
          aria-valuetext={isOldInFront ? 'Old system in front' : 'New system in front'}
          min={0}
          max={100}
          value={cut ?? HALF}
          onChange={(event) => setCut(event.target.valueAsNumber)}
          className="absolute top-1/2 -left-7 h-[100px] w-[calc(100%+56px)] -translate-y-1/2"
        />
      </div>
      <dl className="mt-9 grid gap-x-10 gap-y-4 sm:grid-cols-2">
        <Moved who="The old page moved" bytes={moved.old} />
        <Moved who="The new page moved" bytes={moved.new} />
      </dl>
      <p className="mt-3 max-w-[72ch]">
        One change costs {formatBytes(MEASURES.oldBytes)} on the old page and{' '}
        {formatBytes(MEASURES.newBytes)} on the new one, measured with a class of{' '}
        {MEASURES.students}. About {MEASURES.viewStatePercent}% of the old weight is ViewState, a
        hidden copy of the page.
      </p>
    </div>
  );
}

function Moved({ who, bytes }: { readonly who: string; readonly bytes: number }) {
  return (
    <div className="border-ink border-t-4 pt-2">
      <dt className="font-semibold">{who}</dt>
      <dd
        translate="no"
        className="text-[clamp(30px,4.6vw,48px)] leading-tight font-black tabular-nums"
      >
        {formatBytes(bytes)}
      </dd>
    </div>
  );
}
