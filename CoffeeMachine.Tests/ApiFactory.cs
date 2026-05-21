using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachine.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    public TestClock Clock { get; } = new();
    public StubWeatherService Weather { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            Replace<IClock>(services, Clock);
            Replace<IWeatherService>(services, Weather);
        });
    }

    private static void Replace<T>(IServiceCollection services, T impl) where T : class
    {
        var existing = services.SingleOrDefault(d => d.ServiceType == typeof(T));
        if (existing != null)
            services.Remove(existing);

        services.AddSingleton(typeof(T), impl);
    }
}
