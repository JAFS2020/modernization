namespace School.Api.Data;

/// <summary>The SQL files of /database, included in the program.</summary>
public static class Scripts
{
    public static string Read(string name)
    {
        using var stream = typeof(Scripts).Assembly.GetManifestResourceStream(name)
            ?? throw new FileNotFoundException("There is no such script.", name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
