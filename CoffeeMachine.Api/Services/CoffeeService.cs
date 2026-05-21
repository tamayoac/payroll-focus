using CoffeeMachine.Api.Models;

namespace CoffeeMachine.Api.Services;

public class CoffeeService : ICoffeeService
{
    private const double IcedCoffeeThreshold = 30.0;

    private readonly IRequestCounter _counter;
    private readonly IClock _clock;
    private readonly IWeatherService _weather;

    public CoffeeService(IRequestCounter counter, IClock clock, IWeatherService weather)
    {
        _counter = counter;
        _clock = clock;
        _weather = weather;
    }

    public async Task<BrewResult> BrewAsync()
    {
        var now = _clock.Now;

        if (now.Month == 4 && now.Day == 1)
            return BrewResult.Teapot();

        var count = _counter.Increment();
        if (count % 5 == 0)
            return BrewResult.OutOfCoffee();

        var temperature = await _weather.GetCurrentTemperatureAsync();
        var isHot = temperature.HasValue && temperature.Value > IcedCoffeeThreshold;

        var response = new CoffeeResponse
        {
            Message = isHot
                ? "Your refreshing iced coffee is ready"
                : "Your piping hot coffee is ready",
            Prepared = now.ToString("yyyy-MM-dd'T'HH:mm:sszzz")
        };

        return BrewResult.Success(response);
    }
}
