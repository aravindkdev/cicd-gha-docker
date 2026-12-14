using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

public sealed class ApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task WeatherReturnsFiveForecasts()
    {
        using var client = factory.CreateClient();
        var forecasts = await client.GetFromJsonAsync<JsonElement>("/weatherforecast");

        Assert.Equal(5, forecasts.GetArrayLength());
        foreach (var forecast in forecasts.EnumerateArray())
        {
            Assert.True(DateOnly.TryParse(forecast.GetProperty("date").GetString(), out _));
            Assert.InRange(forecast.GetProperty("temperatureC").GetInt32(), -20, 54);
            Assert.False(string.IsNullOrWhiteSpace(forecast.GetProperty("summary").GetString()));
        }
    }

    [Fact]
    public async Task HealthReportsThatApiIsRunning()
    {
        using var client = factory.CreateClient();
        var health = await client.GetFromJsonAsync<JsonElement>("/health");
        Assert.Equal("healthy", health.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ReadinessFailsWithoutPostgresConfiguration()
    {
        using var app = factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration(
            (_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Postgres:Host"] = "",
            })));
        using var client = app.CreateClient();
        using var response = await client.GetAsync("/health/ready");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task WeatherRejectsUnsupportedMethods()
    {
        using var client = factory.CreateClient();
        using var response = await client.PostAsync("/weatherforecast", content: null);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Theory]
    [InlineData("http://localhost:3000", true)]
    [InlineData("https://untrusted.example", false)]
    public async Task WeatherValidatesCorsOrigin(string origin, bool allowed)
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/weatherforecast");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(allowed, response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins));
        if (allowed)
        {
            Assert.Equal(origin, Assert.Single(origins!));
        }
    }
}
