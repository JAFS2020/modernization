import { Curtain } from '@/parts/curtain';
import { FindTheBug } from '@/parts/find-the-bug';
import { Race } from '@/parts/race';
import { TwoTeachers } from '@/parts/two-teachers';

const CODE = 'https://github.com/JAFS2020/modernization';

export default function Page() {
  return (
    <>
      <main className="mx-auto max-w-[1180px] px-4 pt-8 sm:px-6 sm:pt-12">
        <header className="mb-7 flex flex-wrap items-end justify-between gap-x-10 gap-y-3">
          <h1 className="max-w-[12ch] text-[clamp(38px,7vw,80px)] leading-[0.92]">
            Pull the old system aside.
          </h1>
          <p className="max-w-[30ch] text-lg">
            Same school, same grades. Drag the handle, then change a score on each side.
          </p>
        </header>
        <Curtain />
        <Race />
        <TwoTeachers />
        <FindTheBug />
      </main>
      <footer className="bg-ink mt-20 text-white">
        <div className="mx-auto grid max-w-[1180px] gap-4 px-4 py-10 sm:px-6">
          <p className="max-w-[70ch]">
            Real: the old Web Forms pages, SQL Server, the .NET 10 API and every number on this
            page. They run in the tests of each change. Simulated: the two windows above, with
            sample students.
          </p>
          <p className="flex flex-wrap gap-x-6 gap-y-2">
            {[
              [CODE, 'Read the code'],
              [`${CODE}/tree/main/docs`, 'Documentation'],
              ['https://jafs2020.github.io', 'Portfolio of Jose Fretel'],
            ].map(([url, label]) => (
              <a
                key={url}
                href={url}
                className="inline-block py-1 font-semibold underline outline-white"
              >
                {label}
              </a>
            ))}
          </p>
        </div>
      </footer>
    </>
  );
}
