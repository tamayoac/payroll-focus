using CoffeeMachine.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachine.Api.Controllers;

[ApiController]
[Route("")]
public class CoffeeController : ControllerBase
{
    private readonly ICoffeeService _coffeeService;

    public CoffeeController(ICoffeeService coffeeService)
    {
        _coffeeService = coffeeService;
    }

    [HttpGet("brew-coffee")]
    public async Task<IActionResult> BrewCoffee()
    {
        var result = await _coffeeService.BrewAsync();

        if (result.Body == null)
        {
            Response.StatusCode = result.StatusCode;
            return new EmptyResult();
        }

        return Ok(result.Body);
    }
}
