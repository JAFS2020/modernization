import newPage from '@measured/new-page.json';
import oldPage from '@measured/old-page.json';
import report from '@measured/report.json';

/** Written by the tests of the real systems. Nobody types these numbers. */
export const MEASURES = {
  students: oldPage.students,
  oldBytes: oldPage.sentBytes + oldPage.receivedBytes,
  /** It travels twice: to the server and back. */
  viewStatePercent: Math.round(
    ((2 * oldPage.viewStateBytes) / (oldPage.sentBytes + oldPage.receivedBytes)) * 100,
  ),
  newBytes: newPage.sentBytes + newPage.receivedBytes,
  report,
} as const;

export function formatBytes(bytes: number): string {
  return bytes < 1000 ? `${bytes} bytes` : `${Math.round(bytes / 1000)} KB`;
}
