using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ScheduleSync.Tests;

public class StubTests
{
    [Fact]
    public async Task FrontendServesRazorPage()
    {
        await using var app = new WebApplicationFactory<Frontend.Program>();
        using var client = app.CreateClient();

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Frontend stub", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task BackendServesStatusAndDocumentsEndpoint()
    {
        await using var app = new WebApplicationFactory<Backend.Program>();
        using var client = app.CreateClient();

        using var response = await client.GetAsync("/api/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ScheduleSync backend stub", await response.Content.ReadAsStringAsync());

        using var openApi = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, openApi.StatusCode);
        using var document = JsonDocument.Parse(await openApi.Content.ReadAsStringAsync());
        Assert.True(document.RootElement.GetProperty("paths").TryGetProperty("/api/status", out _));
    }
}
