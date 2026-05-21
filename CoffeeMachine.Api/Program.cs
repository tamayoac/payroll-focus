using CoffeeMachine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBrewCounter, BrewCounter>();
builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

var app = builder.Build();

app.MapGet("/brew-coffee", (IBrewCounter brewCounter, IDateTimeProvider dateTimeProvider) =>
{
    var now = dateTimeProvider.Now;

    if (now.Month == 4 && now.Day == 1)
    {
        return Results.StatusCode(418);
    }

    var count = brewCounter.Increment();

    if (count % 5 == 0)
    {
        return Results.StatusCode(503);
    }

    var response = new
    {
        message = "Your piping hot coffee is ready",
        prepared = now.ToString("yyyy-MM-dd'T'HH:mm:sszzz")
    };

    return Results.Ok(response);
});

app.Run();

public partial class Program { }
