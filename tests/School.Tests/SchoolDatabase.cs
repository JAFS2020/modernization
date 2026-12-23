using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using School.Api.Data;
using School.Api.Reports;

namespace School.Tests;

[CollectionDefinition(Name)]
public sealed class UsesDatabase : ICollectionFixture<SchoolDatabase>
{
    public const string Name = "Real SQL Server";
}

public sealed record Measure(long Reads, long Milliseconds, IReadOnlyList<CourseReport> Report);

/// <summary>
/// A real SQL Server, filled like the old one and then migrated. It measures the old report
/// before the change, because that is what the users had.
/// </summary>
public sealed partial class SchoolDatabase : WebApplicationFactory<SchoolContext>, IAsyncLifetime
{
    public const string Term = "2026-1";
    private const string DatabaseName = "SchoolTests";

    /// <summary>Connection to the server, without a database. In GitHub Actions it is a temporary container.</summary>
    private static readonly string SqlServer = Environment.GetEnvironmentVariable("SCHOOL_SQL")
        ?? throw new InvalidOperationException("Set SCHOOL_SQL to a SQL Server for tests. See the README.");

    public static string Connection => new SqlConnectionStringBuilder(SqlServer) { InitialCatalog = DatabaseName }.ConnectionString;

    public Measure Before { get; private set; } = null!;

    public Measure After { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await RunAsync(SqlServer, $"""
            IF DB_ID('{DatabaseName}') IS NOT NULL
            BEGIN
                ALTER DATABASE {DatabaseName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE {DatabaseName};
            END;
            CREATE DATABASE {DatabaseName};
            ALTER DATABASE {DatabaseName} SET RECOVERY SIMPLE;
            """);
        await RunAsync(Connection, Scripts.Read("01-old-schema.sql"));
        await RunAsync(Connection, Scripts.Read("02-sample-data.sql"));
        await RunAsync(Connection, Scripts.Read("03-old-report.sql"));
        Before = await MeasureAsync("dbo.CourseReport_Old");

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SchoolContext>().Database.MigrateAsync();
        After = await MeasureAsync("dbo.CourseReport");
    }

    public static async Task<int> RunAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection) { CommandTimeout = 300 };
        return await command.ExecuteNonQueryAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("environment", "Development");
        builder.UseSetting("ConnectionStrings:School", Connection);
    }

    async Task IAsyncLifetime.DisposeAsync() => await base.DisposeAsync();

    /// <summary>Counts pages read from memory. Unlike time, they do not depend on the computer.</summary>
    private static async Task<Measure> MeasureAsync(string procedure)
    {
        await using var connection = new SqlConnection(Connection);
        await connection.OpenAsync();
        await using var command = new SqlCommand($"EXEC {procedure} @Term;", connection) { CommandTimeout = 300 };
        command.Parameters.AddWithValue("@Term", Term);

        // The first run prepares the plan and brings the data to memory.
        await ReadAsync(command);

        var fastest = long.MaxValue;
        for (var run = 0; run < 5; run++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            await ReadAsync(command);
            fastest = Math.Min(fastest, (long)System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }

        long reads = 0;
        connection.InfoMessage += (_, info) => reads += LogicalReads().Matches(info.Message).Sum(match => long.Parse(match.Groups[1].ValueSpan, System.Globalization.CultureInfo.InvariantCulture));
        await using (var statistics = new SqlCommand("SET STATISTICS IO ON;", connection))
        {
            await statistics.ExecuteNonQueryAsync();
        }

        var report = await ReadAsync(command);
        return new Measure(reads, fastest, report);
    }

    private static async Task<IReadOnlyList<CourseReport>> ReadAsync(SqlCommand command)
    {
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<CourseReport>();
        while (await reader.ReadAsync())
        {
            rows.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetDecimal(3), reader.GetInt32(4), reader.GetString(5)));
        }

        while (await reader.NextResultAsync())
        {
        }

        return rows;
    }

    [GeneratedRegex(@"(?<!lob )logical reads (\d+)")]
    private static partial Regex LogicalReads();
}
