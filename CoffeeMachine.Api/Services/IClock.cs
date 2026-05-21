namespace CoffeeMachine.Api.Services;

public interface IClock
{
    DateTimeOffset Now { get; }
}
