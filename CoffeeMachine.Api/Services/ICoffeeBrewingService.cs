using CoffeeMachine.Api.Models;

namespace CoffeeMachine.Api.Services;

public interface ICoffeeBrewingService
{
    BrewResult Brew();
}

public class BrewResult
{
    public int StatusCode { get; }
    public BrewCoffeeResponse? Body { get; }

    private BrewResult(int statusCode, BrewCoffeeResponse? body = null)
    {
        StatusCode = statusCode;
        Body = body;
    }

    public static BrewResult Teapot() => new(418);
    public static BrewResult OutOfCoffee() => new(503);
    public static BrewResult Success(BrewCoffeeResponse response) => new(200, response);
}
