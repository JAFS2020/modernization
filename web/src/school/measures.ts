import newPage from '@measured/new-page.json';
import oldPage from '@measured/old-page.json';
import report from '@measured/report.json';

/** Written by the tests of the real systems. Nobody types these numbers. */
export const MEASURES = {
  students: oldPage.students,
  oldBytes: oldPage.sentBytes + oldPage.receivedBytes,
  viewStateBytes: oldPage.viewStateBytes,
  newBytes: newPage.sentBytes + newPage.receivedBytes,
  report,
} as const;

export function formatBytes(bytes: number): string {
  return bytes < 1000 ? `${bytes} bytes` : `${Math.round(bytes / 1000)} KB`;
}
