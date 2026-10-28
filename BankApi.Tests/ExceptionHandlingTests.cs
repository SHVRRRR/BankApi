using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BankApi.Tests;

public class ExceptionHandlingTests
{
    [Fact]
    public async Task UnhandledException_ReturnsProblemDetails()
    {
        using var factory = new BankApiFactory()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("environment", "Production");
            });
    
        using var client = factory.CreateClient();
    
        var response = await client.GetAsync("/api/test-error");
    
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);
    
        var content = await response.Content.ReadAsStringAsync();
    
        Assert.Contains("500", content);
        Assert.DoesNotContain(
            "Sensitive internal exception details",
            content);
    }
}
