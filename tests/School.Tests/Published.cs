using System.Text.Json;

namespace School.Tests;

/// <summary>Numbers and contracts that the website shows. They come from here, never from memory.</summary>
internal static class Published
{
    private static readonly JsonSerializerOptions Indented = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static string Root { get; } = Find(new DirectoryInfo(AppContext.BaseDirectory));

    public static bool IsUpdating => Environment.GetEnvironmentVariable("UPDATE_DOCS") == "1";

    /// <summary>Times change with each computer, so the file is only required to exist.</summary>
    public static void Check(string name, object value)
    {
        var file = Path.Combine(Root, "web", "measured", name);
        if (IsUpdating)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, JsonSerializer.Serialize(value, Indented).ReplaceLineEndings("\n") + "\n");
        }

        Assert.True(File.Exists(file), "Run the tests with UPDATE_DOCS=1 to publish the measures.");
    }

    private static string Find(DirectoryInfo folder) =>
        File.Exists(Path.Combine(folder.FullName, "School.slnx")) ? folder.FullName : Find(folder.Parent!);
}
