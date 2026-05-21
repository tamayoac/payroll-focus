using CoffeeMachine.Api.Models;

namespace CoffeeMachine.Api.Services;

public class CoffeeService : ICoffeeService
{
    private readonly IRequestCounter _counter;
    private readonly IClock _clock;

    public CoffeeService(IRequestCounter counter, IClock clock)
    {
        _counter = counter;
        _clock = clock;
    }

    public BrewResult Brew()
    {
        var now = _clock.Now;

        if (now.Month == 4 && now.Day == 1)
            return BrewResult.Teapot();

        var count = _counter.Increment();
        if (count % 5 == 0)
            return BrewResult.OutOfCoffee();

        var response = new CoffeeResponse
        {
            Message = "Your piping hot coffee is ready",
            Prepared = now.ToString("yyyy-MM-dd'T'HH:mm:sszzz")
        };

        return BrewResult.Success(response);
    }
}
