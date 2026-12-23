using System.ComponentModel.DataAnnotations;

namespace School.Api.Grades;

public sealed record CourseSummary(int Id, string Code, string Name, string Term);

public sealed record GradeRow(int EnrollmentId, string Student, decimal Score, string Version);

/// <param name="Score">Compared as decimal. With whole limits, 20.1 becomes 20 and passes.</param>
/// <param name="Version">The one that came with the row. If it changed, someone else saved first.</param>
public sealed record GradeChange(int EnrollmentId, [Range(typeof(decimal), "0", "20")] decimal Score, [Required] string Version);

public sealed record SaveGrades([Required, MinLength(1), MaxLength(200)] IReadOnlyList<GradeChange> Changes);

/// <summary>Nothing was saved. It brings the current rows, so the teacher can decide.</summary>
public sealed record GradeConflict(string Title, IReadOnlyList<GradeRow> Current);
