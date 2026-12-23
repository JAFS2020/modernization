-- 400 courses in 20 terms, 20,000 students, 120,000 enrollments and 600,000 marks.
-- Everything comes from formulas, so every run creates the same data.
SET NOCOUNT ON;
IF EXISTS (SELECT 1 FROM dbo.Courses) RETURN;

INSERT dbo.Courses (Code, Name, Term)
SELECT
    CONCAT('C', 1000 + n),
    CONCAT(CHOOSE(n % 5 + 1, 'Algebra', 'Biology', 'History', 'Physics', 'Writing'), ' ', n % 20 + 1),
    CONCAT(2017 + (n / 20) / 2, '-', (n / 20) % 2 + 1)
FROM (SELECT value AS n FROM GENERATE_SERIES(0, 399)) AS numbers
ORDER BY n;

INSERT dbo.Students (Name, Email)
SELECT
    CONCAT(
        CHOOSE(n % 10 + 1, 'Ada', 'Bruno', 'Carla', 'Diego', 'Elena', 'Fabio', 'Gina', 'Hugo', 'Irene', 'Javier'), ' ',
        CHOOSE(n / 10 % 8 + 1, 'Rivas', 'Soto', 'Vega', 'Luna', 'Mora', 'Pardo', 'Quiroz', 'Salas'), ' ', n),
    CONCAT('student', n, '@school.example')
FROM (SELECT value AS n FROM GENERATE_SERIES(1, 20000)) AS numbers
ORDER BY n;

INSERT dbo.Enrollments (CourseId, StudentId, Score)
SELECT n % 400 + 1, (n % 20000 * 67 + n / 20000 * 1231) % 20000 + 1, n * 7 % 21
FROM (SELECT value AS n FROM GENERATE_SERIES(0, 119999)) AS numbers
ORDER BY n;

-- Stored out of order, as they would arrive during years of work.
INSERT dbo.Marks (EnrollmentId, Assessment, Score)
SELECT e.Id, a.value, LEAST(20, 4 + e.CourseId % 6 + (e.Id * 7 + a.value * 5) % 13)
FROM dbo.Enrollments AS e
CROSS JOIN GENERATE_SERIES(1, 5) AS a
ORDER BY CHECKSUM(e.Id * 7919 + a.value);
