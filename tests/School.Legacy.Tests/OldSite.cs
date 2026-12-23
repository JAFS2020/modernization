using System.Diagnostics;

namespace School.Legacy.Tests;

/// <summary>Starts the old site once for all the tests.</summary>
public sealed class OldSite : IAsyncLifetime
{
    private Process? _site;

    public static string Root { get; } = Find(new DirectoryInfo(AppContext.BaseDirectory));

    public Uri Address { get; } = new("http://localhost:8099/");

    public async Task InitializeAsync()
    {
        var pages = Path.Combine(Root, "legacy", "School.Legacy");
        var program = Path.Combine(pages, "bin", "School.Legacy.Host.exe");
        _site = Process.Start(OperatingSystem.IsWindows()
            ? new ProcessStartInfo(program, [pages, "8099"])
            : new ProcessStartInfo("mono", [program, pages, "8099"]));

        using var client = new HttpClient { BaseAddress = Address };
        for (var attempt = 0; attempt < 60; attempt++)
        {
            try
            {
                using var answer = await client.GetAsync(new Uri("Grades.aspx", UriKind.Relative));
                answer.EnsureSuccessStatusCode();
                return;
            }
            catch (HttpRequestException) when (attempt < 59)
            {
                await Task.Delay(500);
            }
        }
    }

    public Task DisposeAsync()
    {
        _site?.Kill(entireProcessTree: true);
        _site?.Dispose();
        return Task.CompletedTask;
    }

    private static string Find(DirectoryInfo folder) =>
        File.Exists(Path.Combine(folder.FullName, "School.slnx")) ? folder.FullName : Find(folder.Parent!);
}
