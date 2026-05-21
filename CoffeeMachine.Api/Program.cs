using CoffeeMachine.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IRequestCounter, RequestCounter>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<ICoffeeService, CoffeeService>();

var app = builder.Build();

app.MapControllers();
app.Run();

public partial class Program { }
