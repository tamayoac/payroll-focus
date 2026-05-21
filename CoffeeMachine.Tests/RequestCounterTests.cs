using CoffeeMachine.Api.Services;

namespace CoffeeMachine.Tests;

public class RequestCounterTests
{
    [Fact]
    public void Increment_Sequential()
    {
        var counter = new RequestCounter();

        Assert.Equal(1, counter.Increment());
        Assert.Equal(2, counter.Increment());
        Assert.Equal(3, counter.Increment());
    }

    [Fact]
    public void Reset_BackToZero()
    {
        var counter = new RequestCounter();
        counter.Increment();
        counter.Increment();
        counter.Reset();

        Assert.Equal(1, counter.Increment());
    }

    [Fact]
    public async Task Increment_ThreadSafe()
    {
        var counter = new RequestCounter();
        const int total = 100;

        var tasks = Enumerable.Range(0, total)
            .Select(_ => Task.Run(() => counter.Increment()))
            .ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(total + 1, counter.Increment());
    }
}
