using System.Net;
using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachine.Tests;

public class BrewCoffeeEveryFifthCallTests
{
    [Fact]
    public async Task BrewCoffee_FifthCall_Returns503()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddSingleton<IDateTimeProvider>(new FakeDateTimeProvider());
                });
            });

        var client = factory.CreateClient();

        for (int i = 1; i <= 4; i++)
        {
            var response = await client.GetAsync("/brew-coffee");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var fifthResponse = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, fifthResponse.StatusCode);

        var fifthContent = await fifthResponse.Content.ReadAsStringAsync();
        Assert.Empty(fifthContent);
    }

    [Fact]
    public async Task BrewCoffee_TenthCall_AlsoReturns503()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddSingleton<IDateTimeProvider>(new FakeDateTimeProvider());
                });
            });

        var client = factory.CreateClient();

        for (int i = 1; i <= 9; i++)
        {
            await client.GetAsync("/brew-coffee");
        }

        var tenthResponse = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, tenthResponse.StatusCode);
    }

    [Fact]
    public async Task BrewCoffee_SixthCall_ReturnsOkAfterFifth503()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddSingleton<IDateTimeProvider>(new FakeDateTimeProvider());
                });
            });

        var client = factory.CreateClient();

        for (int i = 1; i <= 5; i++)
        {
            await client.GetAsync("/brew-coffee");
        }

        var sixthResponse = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.OK, sixthResponse.StatusCode);
    }
}
