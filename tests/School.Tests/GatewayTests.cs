using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using School.Gateway;

namespace School.Tests;

/// <summary>One door for both systems: moving a screen is a line of configuration.</summary>
public sealed class GatewayTests : IAsyncLifetime
{
    private readonly Dictionary<string, WebApplication> _systems = [];

    public async Task InitializeAsync()
    {
        foreach (var name in new[] { "old", "new", "api" })
        {
            var system = WebApplication.CreateSlimBuilder();
            system.WebHost.UseUrls("http://127.0.0.1:0");
            var app = system.Build();
            app.Run(context => context.Response.WriteAsync(name));
            await app.StartAsync();
            _systems[name] = app;
        }
    }

    public async Task DisposeAsync()
    {
        foreach (var system in _systems.Values)
        {
            await system.DisposeAsync();
        }
    }

    [Theory]
    [InlineData("/Reports.aspx", "old")]
    [InlineData("/grades/12", "new")]
    [InlineData("/api/courses", "api")]
    public async Task Each_screen_reaches_its_system(string path, string expected) =>
        Assert.Equal(expected, await AskAsync(path));

    [Fact]
    public async Task A_moved_screen_can_go_back() =>
        Assert.Equal("old", await AskAsync("/grades/12", ("ReverseProxy:Routes:grades:ClusterId", "old")));

    private async Task<string> AskAsync(string path, params (string Key, string Value)[] changes)
    {
        using var gateway = new WebApplicationFactory<Door>().WithWebHostBuilder(host =>
        {
            foreach (var (name, system) in _systems)
            {
                host.UseSetting($"ReverseProxy:Clusters:{name}:Destinations:one:Address", system.Urls.First());
            }

            foreach (var (key, value) in changes)
            {
                host.UseSetting(key, value);
            }
        });
        using var client = gateway.CreateClient();
        return await client.GetStringAsync(new Uri(path, UriKind.Relative));
    }
}
