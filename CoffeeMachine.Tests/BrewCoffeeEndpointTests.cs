using System.Net;
using System.Text.Json;

namespace CoffeeMachine.Tests;

public class BrewCoffeeEndpointTests : IClassFixture<CoffeeMachineWebApplicationFactory>
{
    private readonly CoffeeMachineWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public BrewCoffeeEndpointTests(CoffeeMachineWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task BrewCoffee_ReturnsOk_WithMessageAndPreparedDate()
    {
        _factory.FakeDateTimeProvider.Now = new DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.FromHours(8));

        var response = await _client.GetAsync("/brew-coffee");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        var root = json.RootElement;

        Assert.Equal("Your piping hot coffee is ready", root.GetProperty("message").GetString());
        Assert.True(root.TryGetProperty("prepared", out var prepared));
        Assert.False(string.IsNullOrEmpty(prepared.GetString()));
    }

    [Fact]
    public async Task BrewCoffee_PreparedDate_IsIso8601Format()
    {
        _factory.FakeDateTimeProvider.Now = new DateTimeOffset(2024, 2, 3, 11, 56, 24, TimeSpan.FromHours(9));

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        var prepared = json.RootElement.GetProperty("prepared").GetString();

        Assert.Equal("2024-02-03T11:56:24+09:00", prepared);
    }

    [Fact]
    public async Task BrewCoffee_ReturnTeapot418_OnAprilFirst()
    {
        _factory.FakeDateTimeProvider.Now = new DateTimeOffset(2024, 4, 1, 10, 0, 0, TimeSpan.FromHours(8));

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        Assert.Equal((HttpStatusCode)418, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        Assert.Empty(content);
    }

    [Fact]
    public async Task BrewCoffee_ReturnTeapot418_OnAprilFirst_RegardlessOfTime()
    {
        _factory.FakeDateTimeProvider.Now = new DateTimeOffset(2024, 4, 1, 23, 59, 59, TimeSpan.FromHours(-5));

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        Assert.Equal((HttpStatusCode)418, response.StatusCode);
    }
}
