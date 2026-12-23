using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using School.Api.Data;

namespace School.Api.Reports;

/// <summary>Also the shape of what the stored procedure returns.</summary>
public sealed record CourseReport(int CourseId, string Course, int Students, decimal Average, int Passed, string BestStudent);

internal static class ReportEndpoints
{
    public static void MapReports(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/reports/{term:length(6)}", ReadAsync)
            .WithTags("Reports").WithName("ReadReport").WithSummary("Average, passed students and best student of each course");

    private static async Task<Ok<CourseReport[]>> ReadAsync(string term, SchoolContext school, CancellationToken stop) =>
        TypedResults.Ok(await school.Database
            .SqlQuery<CourseReport>($"EXEC dbo.CourseReport @Term = {term}")
            .ToArrayAsync(stop));
}
