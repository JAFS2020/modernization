using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using School.Api.Data;

namespace School.Api.Grades;

internal static class GradeEndpoints
{
    private const int MaxCourses = 50;

    public static void MapGrades(this IEndpointRouteBuilder app)
    {
        var courses = app.MapGroup("/api/courses").WithTags("Grades");
        courses.MapGet("/", ListCoursesAsync).WithName("ListCourses").WithSummary("Lists the first courses of a term");
        courses.MapGet("/{courseId:int}/grades", ListGradesAsync).WithName("ListGrades").WithSummary("Lists the students of a course with their scores");
        courses.MapPut("/{courseId:int}/grades", SaveAsync).WithName("SaveGrades").WithSummary("Saves the changed scores, all or none, and returns only those").ProducesValidationProblem();
    }

    private static async Task<Ok<CourseSummary[]>> ListCoursesAsync(string term, SchoolContext school, CancellationToken stop) =>
        TypedResults.Ok(await school.Courses
            .Where(course => course.Term == term)
            .OrderBy(course => course.Id)
            .Take(MaxCourses)
            .Select(course => new CourseSummary(course.Id, course.Code, course.Name, course.Term))
            .ToArrayAsync(stop));

    private static async Task<Results<Ok<GradeRow[]>, NotFound>> ListGradesAsync(int courseId, SchoolContext school, CancellationToken stop) =>
        await school.Courses.AnyAsync(course => course.Id == courseId, stop)
            ? TypedResults.Ok(await ReadAsync(courseId, school, stop))
            : TypedResults.NotFound();

    private static async Task<Results<Ok<GradeRow[]>, NotFound, Conflict<GradeConflict>>> SaveAsync(
        int courseId, SaveGrades request, SchoolContext school, CancellationToken stop)
    {
        var changes = request.Changes.DistinctBy(change => change.EnrollmentId).ToDictionary(change => change.EnrollmentId);
        var ids = changes.Keys.ToArray();
        var enrollments = await school.Enrollments
            .Where(enrollment => enrollment.CourseId == courseId && ids.Contains(enrollment.Id))
            .ToListAsync(stop);
        if (enrollments.Count != request.Changes.Count)
        {
            // Repeated rows, or students of another course.
            return TypedResults.NotFound();
        }

        foreach (var enrollment in enrollments)
        {
            var change = changes[enrollment.Id];
            enrollment.Score = change.Score;
            school.Entry(enrollment).Property(e => e.Version).OriginalValue = ToBytes(change.Version);
        }

        try
        {
            // One transaction: SaveChanges sends every update or none.
            await school.SaveChangesAsync(stop);
        }
        catch (DbUpdateConcurrencyException)
        {
            school.ChangeTracker.Clear();
            return TypedResults.Conflict(new GradeConflict("Someone saved before you.", await ReadAsync(courseId, school, stop)));
        }

        return TypedResults.Ok(await ReadAsync(courseId, school, stop, ids));
    }

    /// <summary>One query with only the columns of the screen, instead of one query for each student.</summary>
    private static async Task<GradeRow[]> ReadAsync(int courseId, SchoolContext school, CancellationToken stop, int[]? only = null)
    {
        var rows = await school.Enrollments
            .Where(enrollment => enrollment.CourseId == courseId && (only == null || only.Contains(enrollment.Id)))
            .OrderBy(enrollment => enrollment.Student!.Name).ThenBy(enrollment => enrollment.Id)
            .Select(enrollment => new { enrollment.Id, enrollment.Student!.Name, enrollment.Score, enrollment.Version })
            .ToListAsync(stop);
        return [.. rows.Select(row => new GradeRow(row.Id, row.Name, row.Score, Convert.ToBase64String(row.Version)))];
    }

    /// <summary>A broken version matches no row, so it ends as a conflict and never as a saved grade.</summary>
    private static byte[] ToBytes(string version)
    {
        var bytes = new byte[8];
        return Convert.TryFromBase64String(version, bytes, out var written) && written == bytes.Length ? bytes : new byte[8];
    }
}
