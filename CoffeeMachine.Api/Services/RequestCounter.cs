namespace CoffeeMachine.Api.Services;

public class RequestCounter : IRequestCounter
{
    private int _count;

    public int Increment()
    {
        return Interlocked.Increment(ref _count);
    }

    public void Reset()
    {
        Interlocked.Exchange(ref _count, 0);
    }
}
