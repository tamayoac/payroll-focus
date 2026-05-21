using CoffeeMachine.Api.Services;

namespace CoffeeMachine.Tests;

public class StubWeatherService : IWeatherService
{
    public double? Temperature { get; set; } = 25.0;

    public Task<double?> GetCurrentTemperatureAsync()
    {
        return Task.FromResult(Temperature);
    }
}
