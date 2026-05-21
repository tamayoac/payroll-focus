using CoffeeMachine.Api.Models;
using CoffeeMachine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<WeatherSettings>(builder.Configuration.GetSection("Weather"));
builder.Services.AddSingleton<IRequestCounter, RequestCounter>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<ICoffeeService, CoffeeService>();
builder.Services.AddHttpClient<IWeatherService, OpenWeatherService>();

var app = builder.Build();

app.MapControllers();
app.Run();

public partial class Program { }
