using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BankApi.Tests;

public class AuthenticationApiTests
{
    [Fact]
    public async Task GetAccounts_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
    
        var response = await client.GetAsync("/api/accounts");
    
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateAccount_WithUserToken_ReturnsForbidden()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
    
        var token = TestJwtTokens.CreateToken("User");
    
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Nikola", initialBalance = 7500m });
    
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task DevTokenEndpoint_InProduction_ReturnsNotFound()
    {
        using var factory = new BankApiFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("environment", "Production");
            });
    
        using var client = factory.CreateClient();
    
        var response = await client.PostAsync(
            "/api/devtoken", null);
    
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }
}
