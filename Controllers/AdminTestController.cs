
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminTestController : ControllerBase
{
    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "Administrator access granted!",
            username = User.Identity?.Name,
            role = User.IsInRole("Admin") ? "Admin" : "Unknown"
        });
    }
}
