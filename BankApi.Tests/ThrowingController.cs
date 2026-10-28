using Microsoft.AspNetCore.Mvc;

namespace BankApi.Tests;

[ApiController]
[Route("api/test-error")]
public class ThrowingController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        throw new InvalidOperationException(
            "Sensitive internal exception details.");
    }
}