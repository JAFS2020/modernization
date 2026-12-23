export interface Fix {
  readonly name: string;
  readonly why: string;
  readonly before: string;
  readonly after: string;
}

/** The five problems of /database/03-old-report.sql and how 04-new-report.sql solves them. */
export const FIXES: readonly Fix[] = [
  {
    name: 'Clustered key',
    why: 'The marks had no order. Each question read the whole table.',
    before: 'CREATE TABLE dbo.Marks (...)\n-- no key: a heap',
    after: 'PRIMARY KEY CLUSTERED\n    (EnrollmentId, Assessment)',
  },
  {
    name: 'No cursor',
    why: 'It asked twenty times, once for each course. Now it asks once.',
    before: 'WHILE @@FETCH_STATUS = 0\nBEGIN ... WHERE CourseId = @CourseId',
    after: 'JOIN dbo.Enrollments AS e\n    ON e.CourseId = c.Id',
  },
  {
    name: 'Statistics',
    why: 'SQL Server guessed how many rows were coming. Now it knows.',
    before: 'DECLARE @Finals TABLE (...)',
    after: 'CREATE TABLE #Finals (...)',
  },
  {
    name: 'Same type',
    why: 'It converted every row to compare it.',
    before: '@Term nvarchar(6)',
    after: '@Term char(6)',
  },
  {
    name: 'Bare column',
    why: 'A function around the column hides it from the index.',
    before: 'WHERE RTRIM(Term) = @Term',
    after: 'WHERE c.Term = @Term',
  },
];

/** Real code from this project, before a test stopped it. */
export const BUG = {
  lines: [
    'public sealed record GradeChange(',
    '    int EnrollmentId,',
    '    [Range(0, 20)] decimal Score,',
    '    [Required] string Version);',
  ],
  guilty: 2,
} as const;
