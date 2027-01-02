using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ScheduleSync.IntegrationTests;

public class StubTests
{
    [Fact]
    public async Task FrontendServesRazorPage()
    {
        await using var app = new WebApplicationFactory<Frontend.RazorPages.Program>();
        using var client = app.CreateClient();

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Frontend stub", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task BackendServesStatusAndDocumentsEndpoint()
    {
        await using var app = new WebApplicationFactory<Backend.Api.Program>();
        using var client = app.CreateClient();

        using var response = await client.GetAsync("/api/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ScheduleSync backend stub", await response.Content.ReadAsStringAsync());

        using var openApi = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, openApi.StatusCode);
        using var document = JsonDocument.Parse(await openApi.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/status", out _));
    }

    [Fact]
    public async Task CombinedHostServesFrontendAndBackend()
    {
        await using var app = new WebApplicationFactory<Host.Combined.Program>();
        using var client = app.CreateClient();

        using var frontend = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, frontend.StatusCode);
        Assert.Contains("Frontend stub", await frontend.Content.ReadAsStringAsync());

        using var backend = await client.GetAsync("/api/status");
        Assert.Equal(HttpStatusCode.OK, backend.StatusCode);
        Assert.Equal("ScheduleSync backend stub", await backend.Content.ReadAsStringAsync());

        using var openApi = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, openApi.StatusCode);
        using var document = JsonDocument.Parse(await openApi.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/status", out _));
    }
}
