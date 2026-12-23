using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace School.Legacy.Tests;

/// <summary>
/// Describes what the old page does before anyone replaces it. The new one has to keep it.
/// </summary>
public sealed partial class GradebookPageTests(OldSite site) : IClassFixture<OldSite>, IDisposable
{
    private const string FirstScore = "StudentGrid$ctl02$Score";

    // It keeps the cookie that the forms are tied to.
    private readonly HttpClient _browser = Browser.Open(site.Address);

    public void Dispose() => _browser.Dispose();

    [Fact]
    public async Task Saves_a_score_and_shows_it_again()
    {
        var form = await OpenAsync();
        form[FirstScore] = "19";

        var page = await PressSaveAsync(form);

        Assert.Contains("Saved.", page, StringComparison.Ordinal);
        Assert.Equal("19", Fields(page)[FirstScore]);
    }

    [Fact]
    public async Task Rejects_a_score_above_twenty_and_saves_nothing()
    {
        var form = await OpenAsync();
        var before = form[FirstScore];
        form[FirstScore] = "20.5";

        Assert.Contains("Nothing was saved.", await PressSaveAsync(form), StringComparison.Ordinal);
        Assert.Equal(before, (await OpenAsync())[FirstScore]);
    }

    [Fact]
    public async Task Changing_the_course_sends_the_whole_page_back()
    {
        var form = await OpenAsync();
        form.Remove("SaveButton");
        form["CourseList"] = "2";
        form["__EVENTTARGET"] = "CourseList";

        var page = await (await PostAsync(form)).Content.ReadAsStringAsync();

        Assert.Matches("""<option selected="selected" value="2">""", page);
    }

    [Fact]
    public async Task A_changed_viewstate_is_rejected()
    {
        var form = await OpenAsync();
        form["__VIEWSTATE"] = "AAAA" + form["__VIEWSTATE"][4..];

        Assert.False((await PostAsync(form)).IsSuccessStatusCode);
    }

    [Fact]
    public async Task A_form_of_one_person_is_useless_to_another()
    {
        var form = await OpenAsync();
        using var stranger = Browser.Open(site.Address);
        await stranger.GetStringAsync(new Uri("Grades.aspx", UriKind.Relative));

        using var content = new FormUrlEncodedContent(form);
        Assert.False((await stranger.PostAsync(new Uri("Grades.aspx", UriKind.Relative), content)).IsSuccessStatusCode);
    }

    [Fact]
    public async Task The_page_cannot_be_framed_and_its_cookie_only_travels_encrypted()
    {
        var cookies = new CookieContainer();
        using var stranger = Browser.Open(site.Address, cookies);
        using var answer = await stranger.GetAsync(new Uri("Grades.aspx", UriKind.Relative));

        Assert.Equal("DENY", Assert.Single(answer.Headers.GetValues("X-Frame-Options")));
        Assert.Contains(cookies.GetAllCookies(), cookie => cookie.Name == "Visitor");
        Assert.All(cookies.GetAllCookies(), cookie => Assert.True(cookie is { Secure: true, HttpOnly: true }, cookie.Name));
    }

    [Fact]
    public async Task The_search_answers_with_json()
    {
        using var found = JsonDocument.Parse(await _browser.GetStringAsync(new Uri("Search.ashx?course=1&text=ada", UriKind.Relative)));
        Assert.All(found.RootElement.EnumerateArray(), row => Assert.StartsWith("Ada", row.GetProperty("student").GetString(), StringComparison.Ordinal));
        Assert.Equal(3, found.RootElement.GetArrayLength());
    }

    /// <summary>What travels to change one score of a class of 30. The website shows these numbers.</summary>
    [Fact]
    public async Task Changing_one_score_moves_the_whole_page()
    {
        var form = await OpenAsync();
        using var content = new FormUrlEncodedContent(form);
        var sent = (await content.ReadAsByteArrayAsync()).Length;
        var answer = await _browser.PostAsync(new Uri("Grades.aspx", UriKind.Relative), content);
        var received = (await answer.Content.ReadAsByteArrayAsync()).Length;

        // Only Windows updates the number, because Mono writes a longer ViewState. GitHub shows this line in the summary.
        Console.WriteLine($"::notice title=Old page::sent {sent}, received {received}, ViewState {form["__VIEWSTATE"].Length}");
        var file = Path.Combine(OldSite.Root, "web", "measured", "old-page.json");
        if (OperatingSystem.IsWindows() && Environment.GetEnvironmentVariable("UPDATE_DOCS") == "1")
        {
            var numbers = new { students = 30, sentBytes = sent, receivedBytes = received, viewStateBytes = form["__VIEWSTATE"].Length };
            await File.WriteAllTextAsync(file, JsonSerializer.Serialize(numbers, JsonSerializerOptions.Web) + "\n");
        }

        Assert.True(File.Exists(file));
        Assert.True(sent + received > 10_000, $"{sent} + {received}");
    }

    private async Task<Dictionary<string, string>> OpenAsync()
    {
        var form = Fields(await _browser.GetStringAsync(new Uri("Grades.aspx", UriKind.Relative)));
        form["CourseList"] = "1";
        return form;
    }

    private async Task<string> PressSaveAsync(Dictionary<string, string> form) =>
        await (await PostAsync(form)).Content.ReadAsStringAsync();

    private async Task<HttpResponseMessage> PostAsync(Dictionary<string, string> form)
    {
        using var content = new FormUrlEncodedContent(form);
        return await _browser.PostAsync(new Uri("Grades.aspx", UriKind.Relative), content);
    }

    private static Dictionary<string, string> Fields(string page) => Input().Matches(page)
        .Select(match => match.Value)
        .ToDictionary(
            input => WebUtility.HtmlDecode(Name().Match(input).Groups[1].Value),
            input => WebUtility.HtmlDecode(Value().Match(input).Groups[1].Value));

    [GeneratedRegex("<input [^>]*name=[^>]*>")]
    private static partial Regex Input();

    [GeneratedRegex("name=\"([^\"]*)\"")]
    private static partial Regex Name();

    [GeneratedRegex("value=\"([^\"]*)\"")]
    private static partial Regex Value();
}
