namespace CoffeeMachine.Api.Services;

public class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}
