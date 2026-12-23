-- The same answer in one pass.
CREATE OR ALTER PROCEDURE dbo.CourseReport
    @Term char(6) -- The type of the column, so nothing is converted.
AS
BEGIN
    SET NOCOUNT ON;

    -- A temporary table, not a table variable: SQL Server keeps statistics of it and
    -- knows how many rows the next step will read.
    CREATE TABLE #Finals
    (
        CourseId int NOT NULL,
        EnrollmentId int NOT NULL,
        StudentId int NOT NULL,
        Final decimal(9, 4) NOT NULL,
        PRIMARY KEY CLUSTERED (CourseId, EnrollmentId)
    );

    INSERT #Finals (CourseId, EnrollmentId, StudentId, Final)
    SELECT e.CourseId, e.Id, e.StudentId, AVG(m.Score)
    FROM dbo.Courses AS c
    JOIN dbo.Enrollments AS e ON e.CourseId = c.Id
    JOIN dbo.Marks AS m ON m.EnrollmentId = e.Id
    WHERE c.Term = @Term
    GROUP BY e.CourseId, e.Id, e.StudentId;

    WITH Ranked AS
    (
        SELECT CourseId, StudentId, Final,
            ROW_NUMBER() OVER (PARTITION BY CourseId ORDER BY Final DESC, EnrollmentId) AS Place
        FROM #Finals
    )
    SELECT
        c.Id AS CourseId,
        c.Name AS Course,
        COUNT(*) AS Students,
        CAST(AVG(r.Final) AS decimal(5, 2)) AS Average,
        SUM(CASE WHEN r.Final >= 11 THEN 1 ELSE 0 END) AS Passed,
        MAX(CASE WHEN r.Place = 1 THEN s.Name END) AS BestStudent
    FROM Ranked AS r
    JOIN dbo.Courses AS c ON c.Id = r.CourseId
    LEFT JOIN dbo.Students AS s ON s.Id = r.StudentId AND r.Place = 1
    GROUP BY c.Id, c.Name
    ORDER BY c.Id;
END;
