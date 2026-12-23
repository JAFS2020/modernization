using System.Net;

namespace School.Legacy.Tests;

/// <summary>
/// Keeps its cookies as a browser does. Browsers also send secure cookies to localhost
/// without HTTPS, and HttpClient does not.
/// </summary>
internal sealed class Browser(CookieContainer cookies) : DelegatingHandler(new HttpClientHandler { UseCookies = false })
{
    public static HttpClient Open(Uri address, CookieContainer? cookies = null) =>
        new(new Browser(cookies ?? new CookieContainer())) { BaseAddress = address };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var encrypted = new UriBuilder(request.RequestUri!) { Scheme = Uri.UriSchemeHttps }.Uri;
        if (cookies.GetCookieHeader(encrypted) is { Length: > 0 } known)
        {
            request.Headers.Add("Cookie", known);
        }

        var answer = await base.SendAsync(request, cancellationToken);
        if (answer.Headers.TryGetValues("Set-Cookie", out var received))
        {
            foreach (var cookie in received)
            {
                cookies.SetCookies(encrypted, cookie);
            }
        }

        return answer;
    }
}
