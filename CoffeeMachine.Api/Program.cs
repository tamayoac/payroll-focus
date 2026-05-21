using CoffeeMachine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IBrewCounter, BrewCounter>();
builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
builder.Services.AddScoped<ICoffeeBrewingService, CoffeeBrewingService>();

var app = builder.Build();

app.MapControllers();
app.Run();

public partial class Program { }
