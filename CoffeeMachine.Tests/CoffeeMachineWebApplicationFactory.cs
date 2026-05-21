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
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
            if (descriptor != null)
                services.Remove(descriptor);

            services.AddSingleton<IDateTimeProvider>(FakeDateTimeProvider);
        });
    }
}
