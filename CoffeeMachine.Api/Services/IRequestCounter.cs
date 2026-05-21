namespace CoffeeMachine.Api.Services;

public interface IRequestCounter
{
    int Increment();
    void Reset();
}
