
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BankApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevTokenController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public DevTokenController(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    [AllowAnonymous]
    [HttpPost]
    public IActionResult CreateToken()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var encodedKey = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(encodedKey))
            return StatusCode(500, new { error = "JWT key is not configured." });

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(encodedKey));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);
       
        var claims = new[]
        {
    new Claim(ClaimTypes.Name, "dev-user"),
    new Claim(ClaimTypes.Role, "Admin")
};

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return Ok(new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(token),
            tokenType = "Bearer",
            expiresInMinutes = 15
        });
    }
}
