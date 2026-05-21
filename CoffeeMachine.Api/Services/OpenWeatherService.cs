using System.Text.Json;
using CoffeeMachine.Api.Models;
using Microsoft.Extensions.Options;

namespace CoffeeMachine.Api.Services;

public class OpenWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly WeatherSettings _settings;

    public OpenWeatherService(HttpClient httpClient, IOptions<WeatherSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task<double?> GetCurrentTemperatureAsync()
    {
        try
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={_settings.City}&appid={_settings.ApiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(content);
            return json.RootElement
                .GetProperty("main")
                .GetProperty("temp")
                .GetDouble();
        }
        catch
        {
            return null;
        }
    }
}
