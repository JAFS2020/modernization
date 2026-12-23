using School.Legacy.Data;

namespace School.Tests;

/// <summary>The migration only adds, so the old code has to keep working without changes.</summary>
[Collection(UsesDatabase.Name)]
public sealed class OldSystemTests(SchoolDatabase school)
{
    // The old driver writes this word without spaces.
    private readonly SqlGradebook _old = new(SchoolDatabase.Connection.Replace("Trust Server Certificate", "TrustServerCertificate", StringComparison.Ordinal));

    [Fact]
    public void The_old_system_works_on_the_new_tables()
    {
        Assert.NotEmpty(school.After.Report);
        var row = _old.GetStudents(10)[0];

        _old.Save(10, new Dictionary<int, decimal> { [row.EnrollmentId] = 13.5m });

        Assert.Equal(50, _old.GetCourses().Count);
        Assert.Equal(13.5m, _old.GetStudents(10)[0].Score);
    }

    [Fact]
    public void The_old_system_undoes_everything_when_one_score_fails()
    {
        var row = _old.GetStudents(11)[0];
        var stranger = _old.GetStudents(12)[0];
        var scores = new Dictionary<int, decimal> { [row.EnrollmentId] = 1, [stranger.EnrollmentId] = 1 };

        Assert.Throws<InvalidOperationException>(() => _old.Save(11, scores));

        Assert.Equal(row.Score, _old.GetStudents(11)[0].Score);
    }
}
