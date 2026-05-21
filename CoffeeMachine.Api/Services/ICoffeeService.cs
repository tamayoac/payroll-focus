using CoffeeMachine.Api.Models;

namespace CoffeeMachine.Api.Services;

public interface ICoffeeService
{
    Task<BrewResult> BrewAsync();
}

public class BrewResult
{
    public int StatusCode { get; }
    public CoffeeResponse? Body { get; }

    private BrewResult(int statusCode, CoffeeResponse? body = null)
    {
        StatusCode = statusCode;
        Body = body;
    }

    public static BrewResult Teapot() => new(418);
    public static BrewResult OutOfCoffee() => new(503);
    public static BrewResult Success(CoffeeResponse response) => new(200, response);
}
