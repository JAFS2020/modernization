using System.Net.Http.Json;
using School.Api.Reports;

namespace School.Tests;

[Collection(UsesDatabase.Name)]
public sealed class ReportTests(SchoolDatabase school)
{
    [Fact]
    public void The_new_report_gives_the_same_answer()
    {
        Assert.Equal(20, school.After.Report.Count);
        Assert.Equal(school.Before.Report, school.After.Report);
    }

    [Fact]
    public void The_new_report_reads_at_least_ten_times_less()
    {
        Published.Check("report.json", new
        {
            readsBefore = school.Before.Reads,
            readsAfter = school.After.Reads,
            millisecondsBefore = school.Before.Milliseconds,
            millisecondsAfter = school.After.Milliseconds,
        });
        Assert.True(school.Before.Reads > school.After.Reads * 10, $"{school.Before.Reads} before, {school.After.Reads} after");
    }

    [Fact]
    public async Task The_api_returns_the_report()
    {
        using var client = school.CreateClient();
        var report = await client.GetFromJsonAsync<CourseReport[]>($"/api/reports/{SchoolDatabase.Term}");
        Assert.Equal(school.Before.Report, report);
    }

    [Fact]
    public async Task A_strange_term_is_only_a_term_without_courses()
    {
        using var client = school.CreateClient();
        Assert.Empty((await client.GetFromJsonAsync<CourseReport[]>("/api/reports/" + Uri.EscapeDataString("' OR 1")))!);
    }
}
