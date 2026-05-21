using System.Text.Json.Serialization;

namespace CoffeeMachine.Api.Models;

public class BrewCoffeeResponse
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("prepared")]
    public string Prepared { get; set; } = string.Empty;
}
