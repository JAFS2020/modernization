import type { GradeChange, GradeConflict, GradeRow } from './api';

/**
 * Stands in for the API on the published page. It follows the same contract, because its
 * types are generated from the C# code, and the same rules that the tests check there.
 */
export interface Gradebook {
  readonly rows: readonly GradeRow[];
  /** Grows with every write, like the rowversion of SQL Server. */
  readonly clock: number;
}

export type Answer =
  | { readonly status: 200; readonly body: readonly GradeRow[] }
  | { readonly status: 409; readonly body: GradeConflict }
  | { readonly status: 400 | 404 };

const MAX_SCORE = 20;

const STUDENTS = [
  ['Ada Rivas', 15],
  ['Bruno Soto', 9],
  ['Carla Vega', 16],
  ['Diego Luna', 12],
  ['Elena Mora', 18],
  ['Fabio Pardo', 7],
  ['Gina Salas', 13],
] as const;

export function openGradebook(): Gradebook {
  return {
    rows: STUDENTS.map(([student, score], index) => ({
      enrollmentId: index + 1,
      student,
      score,
      version: '1',
    })),
    clock: 1,
  };
}

/** The scale of the school: from 0 to 20, with one decimal at most. */
export function parseScore(text: string): number | null {
  const score = /^\d{1,2}(\.\d)?$/.test(text.trim()) ? Number(text) : Number.NaN;
  return score <= MAX_SCORE ? score : null;
}

/** The new system: all the changes or none, and never over someone else. */
export function save(
  book: Gradebook,
  changes: readonly GradeChange[],
): { book: Gradebook; answer: Answer } {
  const isValid =
    changes.length > 0 && changes.every(({ score }) => score >= 0 && score <= MAX_SCORE);
  if (!isValid) return { book, answer: { status: 400 } };

  const known = new Map(book.rows.map((row) => [row.enrollmentId, row]));
  if (changes.some(({ enrollmentId }) => !known.has(enrollmentId))) {
    return { book, answer: { status: 404 } };
  }
  if (changes.some((change) => known.get(change.enrollmentId)?.version !== change.version)) {
    const body = { title: 'Someone saved before you.', current: [...book.rows] };
    return { book, answer: { status: 409, body } };
  }

  const next = write(
    book,
    new Map(changes.map(({ enrollmentId, score }) => [enrollmentId, score])),
  );
  const ids = new Set(changes.map(({ enrollmentId }) => enrollmentId));
  return {
    book: next,
    answer: { status: 200, body: next.rows.filter((row) => ids.has(row.enrollmentId)) },
  };
}

/** The old system: the last one to press the button wins, and nobody is told. */
export function overwrite(book: Gradebook, scores: ReadonlyMap<number, number>): Gradebook {
  return write(book, scores);
}

function write(book: Gradebook, scores: ReadonlyMap<number, number>): Gradebook {
  const clock = book.clock + 1;
  return {
    clock,
    rows: book.rows.map((row) => {
      const score = scores.get(row.enrollmentId);
      return score === undefined ? row : { ...row, score, version: String(clock) };
    }),
  };
}
