using CoffeeMachine.Api.Models;

namespace CoffeeMachine.Api.Services;

public class CoffeeBrewingService : ICoffeeBrewingService
{
    private readonly IBrewCounter _counter;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CoffeeBrewingService(IBrewCounter counter, IDateTimeProvider dateTimeProvider)
    {
        _counter = counter;
        _dateTimeProvider = dateTimeProvider;
    }

    public BrewResult Brew()
    {
        var now = _dateTimeProvider.Now;

        if (IsAprilFools(now))
            return BrewResult.Teapot();

        var requestNumber = _counter.Increment();
        if (requestNumber % 5 == 0)
            return BrewResult.OutOfCoffee();

        var response = new BrewCoffeeResponse
        {
            Message = "Your piping hot coffee is ready",
            Prepared = now.ToString("yyyy-MM-dd'T'HH:mm:sszzz")
        };

        return BrewResult.Success(response);
    }

    private static bool IsAprilFools(DateTimeOffset date)
    {
        return date.Month == 4 && date.Day == 1;
    }
}
