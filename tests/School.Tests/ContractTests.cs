namespace School.Tests;

[Collection(UsesDatabase.Name)]
public sealed class ContractTests(SchoolDatabase school)
{
    /// <summary>The TypeScript types come from this file. To accept a change: UPDATE_DOCS=1 dotnet test</summary>
    [Fact]
    public async Task The_published_contract_matches_the_code()
    {
        var file = Path.Combine(Published.Root, "docs", "api", "openapi.json");
        using var client = school.CreateClient();
        var current = (await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative))).ReplaceLineEndings("\n") + "\n";
        if (Published.IsUpdating)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllTextAsync(file, current);
        }

        Assert.Equal((await File.ReadAllTextAsync(file)).ReplaceLineEndings("\n"), current);
    }
}
