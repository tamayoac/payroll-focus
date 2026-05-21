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
    public void Reset_StartsCountingFromZeroAgain()
    {
        var counter = new BrewCounter();
        counter.Increment();
        counter.Increment();
        counter.Reset();

        Assert.Equal(1, counter.Increment());
    }

    [Fact]
    public async Task Increment_HandlesParallelAccess()
    {
        var counter = new BrewCounter();
        const int totalCalls = 100;

        var tasks = Enumerable.Range(0, totalCalls)
            .Select(_ => Task.Run(() => counter.Increment()))
            .ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(totalCalls + 1, counter.Increment());
    }
}
