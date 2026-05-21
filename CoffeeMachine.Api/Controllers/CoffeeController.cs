using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachine.Api.Controllers;

[ApiController]
[Route("")]
public class CoffeeController : ControllerBase
{
    private readonly ICoffeeBrewingService _brewingService;

    public CoffeeController(ICoffeeBrewingService brewingService)
    {
        _brewingService = brewingService;
    }

    [HttpGet("brew-coffee")]
    public IActionResult BrewCoffee()
    {
        var result = _brewingService.Brew();

        if (result.Body == null)
        {
            Response.StatusCode = result.StatusCode;
            return new EmptyResult();
        }

        return Ok(result.Body);
    }
}
