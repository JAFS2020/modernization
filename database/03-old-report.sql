-- The report as it was found. It is correct, and slow for five reasons:
-- 1. RTRIM around the column hides it from any index.
-- 2. nvarchar against char makes SQL Server convert every row.
-- 3. The cursor reads the whole Marks table again for each course.
-- 4. A table variable has no statistics, so the plan is a guess.
-- 5. The best student needs a second trip over the same rows.
CREATE OR ALTER PROCEDURE dbo.CourseReport_Old
    @Term nvarchar(6)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Finals TABLE (EnrollmentId int, StudentId int, Final decimal(9, 4));
    DECLARE @Report TABLE
        (CourseId int, Course nvarchar(100), Students int, Average decimal(5, 2), Passed int, BestStudent nvarchar(100));
    DECLARE @CourseId int, @Course nvarchar(100);

    DECLARE courses CURSOR FOR
        SELECT Id, Name FROM dbo.Courses WHERE RTRIM(Term) = @Term;
    OPEN courses;
    FETCH NEXT FROM courses INTO @CourseId, @Course;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DELETE FROM @Finals;

        INSERT @Finals (EnrollmentId, StudentId, Final)
        SELECT e.Id, e.StudentId, AVG(m.Score)
        FROM dbo.Enrollments AS e
        JOIN dbo.Marks AS m ON m.EnrollmentId = e.Id
        WHERE e.CourseId = @CourseId
        GROUP BY e.Id, e.StudentId;

        INSERT @Report (CourseId, Course, Students, Average, Passed, BestStudent)
        SELECT @CourseId, @Course, COUNT(*), AVG(Final), SUM(CASE WHEN Final >= 11 THEN 1 ELSE 0 END),
            (SELECT TOP (1) s.Name
             FROM @Finals AS best
             JOIN dbo.Students AS s ON s.Id = best.StudentId
             ORDER BY best.Final DESC, best.EnrollmentId)
        FROM @Finals;

        FETCH NEXT FROM courses INTO @CourseId, @Course;
    END;
    CLOSE courses;
    DEALLOCATE courses;

    SELECT CourseId, Course, Students, Average, Passed, BestStudent FROM @Report ORDER BY CourseId;
END;
