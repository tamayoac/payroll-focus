using CoffeeMachine.Api.Services;

namespace CoffeeMachine.Tests;

public class BrewCounterTests
{
    [Fact]
    public void Increment_ReturnsSequentialValues()
    {
        var counter = new BrewCounter();

        Assert.Equal(1, counter.Increment());
        Assert.Equal(2, counter.Increment());
        Assert.Equal(3, counter.Increment());
    }

    [Fact]
    public void Reset_SetsCountBackToZero()
    {
        var counter = new BrewCounter();
        counter.Increment();
        counter.Increment();

        counter.Reset();

        Assert.Equal(1, counter.Increment());
    }

    [Fact]
    public async Task Increment_IsThreadSafe()
    {
        var counter = new BrewCounter();
        var tasks = Enumerable.Range(0, 100)
            .Select(_ => Task.Run(() => counter.Increment()))
            .ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(101, counter.Increment());
    }
}
