using System.Net;
using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeMachine.Tests;

public class BrewCoffeeEveryFifthCallTests
{
    private WebApplicationFactory<Program> CreateIsolatedFactory()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var existing = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
                    if (existing != null)
                        services.Remove(existing);

                    services.AddSingleton<IDateTimeProvider>(new FakeDateTimeProvider());
                });
            });
    }

    [Fact]
    public async Task FifthCall_Returns503_ServiceUnavailable()
    {
        await using var factory = CreateIsolatedFactory();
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
    public async Task TenthCall_AlsoReturns503()
    {
        await using var factory = CreateIsolatedFactory();
        var client = factory.CreateClient();

        for (int i = 1; i <= 9; i++)
            await client.GetAsync("/brew-coffee");

        var tenth = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, tenth.StatusCode);
    }

    [Fact]
    public async Task SixthCall_ReturnsOk_AfterFifthWas503()
    {
        await using var factory = CreateIsolatedFactory();
        var client = factory.CreateClient();

        for (int i = 1; i <= 5; i++)
            await client.GetAsync("/brew-coffee");

        var sixth = await client.GetAsync("/brew-coffee");
        Assert.Equal(HttpStatusCode.OK, sixth.StatusCode);
    }
}
