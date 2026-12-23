-- The tables as the old system left them. Three problems are here on purpose:
-- Marks has no key (a heap), nothing indexes Enrollments by course, and no foreign key protects the data.
IF OBJECT_ID('dbo.Courses') IS NULL
BEGIN
    CREATE TABLE dbo.Courses
    (
        Id int IDENTITY PRIMARY KEY CLUSTERED,
        Code varchar(10) NOT NULL,
        Name nvarchar(100) NOT NULL,
        Term char(6) NOT NULL
    );
    CREATE TABLE dbo.Students
    (
        Id int IDENTITY PRIMARY KEY CLUSTERED,
        Name nvarchar(100) NOT NULL,
        Email varchar(200) NOT NULL
    );
    CREATE TABLE dbo.Enrollments
    (
        Id int IDENTITY PRIMARY KEY CLUSTERED,
        CourseId int NOT NULL,
        StudentId int NOT NULL,
        Score decimal(4, 1) NOT NULL
    );
    CREATE TABLE dbo.Marks
    (
        EnrollmentId int NOT NULL,
        Assessment tinyint NOT NULL,
        Score decimal(4, 1) NOT NULL
    );
END;
