namespace CoffeeMachine.Api.Services;

public interface IDateTimeProvider
{
    DateTimeOffset Now { get; }
}
