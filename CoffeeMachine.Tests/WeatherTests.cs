using System.Net;
using System.Text.Json;

namespace CoffeeMachine.Tests;

public class WeatherTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public WeatherTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HotDay_ReturnsIcedCoffee()
    {
        SetNormalDay(35.0);

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        var msg = await GetMessage(response);
        Assert.Equal("Your refreshing iced coffee is ready", msg);
    }

    [Fact]
    public async Task Exactly30_StillHotCoffee()
    {
        SetNormalDay(30.0);

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        var msg = await GetMessage(response);
        Assert.Equal("Your piping hot coffee is ready", msg);
    }

    [Fact]
    public async Task ColdDay_HotCoffee()
    {
        SetNormalDay(20.0);

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        var msg = await GetMessage(response);
        Assert.Equal("Your piping hot coffee is ready", msg);
    }

    [Fact]
    public async Task WeatherUnavailable_FallsBackToHotCoffee()
    {
        SetNormalDay(null);

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        var msg = await GetMessage(response);
        Assert.Equal("Your piping hot coffee is ready", msg);
    }

    [Fact]
    public async Task AprilFirst_Wins_OverHotWeather()
    {
        _factory.Clock.Now = new DateTimeOffset(2024, 4, 1, 14, 0, 0, TimeSpan.FromHours(8));
        _factory.Weather.Temperature = 35.0;

        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/brew-coffee");

        Assert.Equal((HttpStatusCode)418, response.StatusCode);
    }

    private void SetNormalDay(double? temp)
    {
        _factory.Clock.Now = new DateTimeOffset(2024, 7, 15, 14, 0, 0, TimeSpan.FromHours(8));
        _factory.Weather.Temperature = temp;
    }

    private static async Task<string?> GetMessage(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(content);
        return json.RootElement.GetProperty("message").GetString();
    }
}
