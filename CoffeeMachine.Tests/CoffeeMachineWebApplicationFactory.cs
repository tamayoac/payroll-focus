using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachine.Tests;

public class CoffeeMachineWebApplicationFactory : WebApplicationFactory<Program>
{
    public FakeDateTimeProvider FakeDateTimeProvider { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var existing = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
            if (existing != null)
                services.Remove(existing);

            services.AddSingleton<IDateTimeProvider>(FakeDateTimeProvider);
        });
    }
}
