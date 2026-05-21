using CoffeeMachine.Api.Services;

namespace CoffeeMachine.Tests;

public class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset Now { get; set; } = new DateTimeOffset(2024, 6, 15, 10, 30, 0, TimeSpan.FromHours(8));
}
