using System.Net;
using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachine.Tests;

public class OutOfCoffeeTests
{
    private WebApplicationFactory<Program> BuildFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b =>
            {
                b.ConfigureServices(services =>
                {
                    Replace<IClock>(services, new TestClock());
                    Replace<IWeatherService>(services, new StubWeatherService());
                });
            });
    }

    private static void Replace<T>(IServiceCollection services, T impl) where T : class
    {
        var existing = services.SingleOrDefault(d => d.ServiceType == typeof(T));
        if (existing != null)
            services.Remove(existing);

        services.AddSingleton(typeof(T), impl);
    }

    [Fact]
    public async Task FifthCall_Returns503()
    {
        await using var factory = BuildFactory();
        var client = factory.CreateClient();

        for (int i = 1; i <= 4; i++)
        {
            var ok = await client.GetAsync("/brew-coffee");
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        }

        var fifth = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, fifth.StatusCode);

        var body = await fifth.Content.ReadAsStringAsync();
        Assert.Empty(body);
    }

    [Fact]
    public async Task TenthCall_Also503()
    {
        await using var factory = BuildFactory();
        var client = factory.CreateClient();

        for (int i = 1; i <= 9; i++)
            await client.GetAsync("/brew-coffee");

        var tenth = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, tenth.StatusCode);
    }

    [Fact]
    public async Task SixthCall_BackToOk()
    {
        await using var factory = BuildFactory();
        var client = factory.CreateClient();

        for (int i = 1; i <= 5; i++)
            await client.GetAsync("/brew-coffee");

        var sixth = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.OK, sixth.StatusCode);
    }
}
