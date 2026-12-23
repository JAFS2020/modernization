using System.Net;
using System.Net.Http.Json;
using School.Api.Grades;

namespace School.Tests;

[Collection(UsesDatabase.Name)]
public sealed class GradesTests(SchoolDatabase school) : IDisposable
{
    private readonly HttpClient _client = school.CreateClient();

    public void Dispose() => _client.Dispose();

    [Fact]
    public async Task Lists_the_courses_of_a_term()
    {
        var courses = await _client.GetFromJsonAsync<CourseSummary[]>($"/api/courses?term={SchoolDatabase.Term}");
        Assert.Equal(20, courses!.Length);
        Assert.All(courses, course => Assert.Equal(SchoolDatabase.Term, course.Term));
    }

    [Fact]
    public async Task Saves_only_the_changed_scores()
    {
        var rows = await ListAsync(1);

        var answer = await SaveAsync(1, new GradeChange(rows[0].EnrollmentId, 17.5m, rows[0].Version));

        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        var returned = Assert.Single((await answer.Content.ReadFromJsonAsync<GradeRow[]>())!);
        var saved = await ListAsync(1);
        Assert.Equal(17.5m, saved[0].Score);
        Assert.Equal(saved[0], returned);
        Assert.Equal(rows[1..], saved[1..]);
    }

    /// <summary>The same work as the old page, to compare what travels.</summary>
    [Fact]
    public async Task Changing_one_score_moves_less_than_a_kilobyte()
    {
        var row = (await ListAsync(8))[0];
        using var request = JsonContent.Create(new SaveGrades([new GradeChange(row.EnrollmentId, 12, row.Version)]));
        var sent = (await request.ReadAsByteArrayAsync()).Length;

        var answer = await _client.PutAsync(new Uri("/api/courses/8/grades", UriKind.Relative), request);
        var received = (await answer.Content.ReadAsByteArrayAsync()).Length;

        Published.Check("new-page.json", new { sentBytes = sent, receivedBytes = received });
        Assert.True(sent + received < 1_000, $"{sent} + {received}");
    }

    [Fact]
    public async Task Two_teachers_cannot_erase_each_other()
    {
        var row = (await ListAsync(2))[0];
        await SaveAsync(2, new GradeChange(row.EnrollmentId, 18, row.Version));

        var second = await SaveAsync(2, new GradeChange(row.EnrollmentId, 5, row.Version));

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal(18, (await second.Content.ReadFromJsonAsync<GradeConflict>())!.Current[0].Score);
        Assert.Equal(18, (await ListAsync(2))[0].Score);
    }

    [Fact]
    public async Task The_new_screen_notices_a_change_made_in_the_old_one()
    {
        var row = (await ListAsync(3))[0];
        await SchoolDatabase.RunAsync(SchoolDatabase.Connection, $"UPDATE dbo.Enrollments SET Score = 14 WHERE Id = {row.EnrollmentId} AND CourseId = 3;");

        var answer = await SaveAsync(3, new GradeChange(row.EnrollmentId, 5, row.Version));

        Assert.Equal(HttpStatusCode.Conflict, answer.StatusCode);
    }

    [Fact]
    public async Task Saves_all_the_scores_or_none()
    {
        var rows = await ListAsync(4);

        var answer = await SaveAsync(4, new GradeChange(rows[0].EnrollmentId, 1, rows[0].Version), new GradeChange(rows[1].EnrollmentId, 1, "old"));

        Assert.Equal(HttpStatusCode.Conflict, answer.StatusCode);
        Assert.Equal(rows, await ListAsync(4));
    }

    [Fact]
    public async Task A_teacher_cannot_reach_students_of_another_course()
    {
        var stranger = (await ListAsync(6))[0];
        Assert.Equal(HttpStatusCode.NotFound, (await SaveAsync(5, new GradeChange(stranger.EnrollmentId, 20, stranger.Version))).StatusCode);
    }

    [Theory]
    [InlineData("20.1")]
    [InlineData("-1")]
    public async Task Scores_outside_the_scale_are_rejected(string score)
    {
        var row = (await ListAsync(7))[0];
        var change = new GradeChange(row.EnrollmentId, decimal.Parse(score, System.Globalization.CultureInfo.InvariantCulture), row.Version);
        Assert.Equal(HttpStatusCode.BadRequest, (await SaveAsync(7, change)).StatusCode);
    }

    [Theory]
    [InlineData("""{"changes":[]}""")]
    [InlineData("{}")]
    [InlineData("not json")]
    public async Task Bad_requests_never_break_the_api(string body)
    {
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PutAsync(new Uri("/api/courses/1/grades", UriKind.Relative), content)).StatusCode);
    }

    [Fact]
    public async Task A_course_that_does_not_exist_is_not_found() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(new Uri("/api/courses/9999/grades", UriKind.Relative))).StatusCode);

    private async Task<GradeRow[]> ListAsync(int course) =>
        (await _client.GetFromJsonAsync<GradeRow[]>($"/api/courses/{course}/grades"))!;

    private Task<HttpResponseMessage> SaveAsync(int course, params GradeChange[] changes) =>
        _client.PutAsJsonAsync($"/api/courses/{course}/grades", new SaveGrades(changes));
}
