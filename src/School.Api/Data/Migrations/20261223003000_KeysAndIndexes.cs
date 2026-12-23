using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.Api.Data.Migrations;

/// <summary>
/// Everything here only adds, so the old system keeps working on the same tables. The old
/// report stays too, to compare both.
/// </summary>
public partial class KeysAndIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Sorts the marks of a student next to each other on disk. It was a heap.
        migrationBuilder.AddPrimaryKey("PK_Marks", "Marks", ["EnrollmentId", "Assessment"])
            .Annotation("SqlServer:Clustered", true);

        migrationBuilder.CreateIndex("IX_Courses_Term", "Courses", "Term");

        // Finds the students of a course, with the score at hand.
        migrationBuilder.CreateIndex("IX_Enrollments_CourseId_StudentId", "Enrollments", ["CourseId", "StudentId"], unique: true)
            .Annotation("SqlServer:Include", new[] { "Score" });
        migrationBuilder.CreateIndex("IX_Enrollments_StudentId", "Enrollments", "StudentId");

        migrationBuilder.AddForeignKey("FK_Enrollments_Courses_CourseId", "Enrollments", "CourseId", "Courses", principalColumn: "Id");
        migrationBuilder.AddForeignKey("FK_Enrollments_Students_StudentId", "Enrollments", "StudentId", "Students", principalColumn: "Id");
        migrationBuilder.AddForeignKey("FK_Marks_Enrollments_EnrollmentId", "Marks", "EnrollmentId", "Enrollments", principalColumn: "Id");

        // Tells when two people edit the same grade.
        migrationBuilder.AddColumn<byte[]>("Version", "Enrollments", type: "rowversion", rowVersion: true, nullable: false);

        migrationBuilder.Sql(Scripts.Read("03-old-report.sql"));
        migrationBuilder.Sql(Scripts.Read("04-new-report.sql"));
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.CourseReport;");
        migrationBuilder.DropColumn("Version", "Enrollments");
        migrationBuilder.DropForeignKey("FK_Marks_Enrollments_EnrollmentId", "Marks");
        migrationBuilder.DropForeignKey("FK_Enrollments_Students_StudentId", "Enrollments");
        migrationBuilder.DropForeignKey("FK_Enrollments_Courses_CourseId", "Enrollments");
        migrationBuilder.DropIndex("IX_Enrollments_StudentId", "Enrollments");
        migrationBuilder.DropIndex("IX_Enrollments_CourseId_StudentId", "Enrollments");
        migrationBuilder.DropIndex("IX_Courses_Term", "Courses");
        migrationBuilder.DropPrimaryKey("PK_Marks", "Marks");
    }
}
