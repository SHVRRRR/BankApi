using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BankApi.Tests;

public class AccountsApiTests
{
    [Fact]
    public async Task GetAccounts_ReturnsOk()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.GetAsync("/api/accounts");
    
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAccounts_ReturnsJsonArray()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.GetAsync("/api/accounts");
    
        response.EnsureSuccessStatusCode();
    
        var content = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(content);
    
        Assert.Equal(JsonValueKind.Array, json.RootElement.ValueKind);
    }

    [Fact]
    public async Task CreateAccount_WithValidRequest_ReturnsCreated()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var request = new
        {
            owner = "Nikola",
            initialBalance = 7500m
        };
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts", request);
    
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    
        var account = await response.Content.ReadFromJsonAsync<JsonElement>();
    
        Assert.Equal("Nikola", account.GetProperty("owner").GetString());
        Assert.Equal(7500m, account.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task CreateAccount_WithNegativeBalance_ReturnsBadRequest()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var request = new
        {
            owner = "Nikola",
            initialBalance = -100m
        };
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts", request);
    
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateAccount_WithDuplicateOwner_ReturnsBadRequest()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var firstRequest = new
        {
            owner = "Nikola",
            initialBalance = 1000m
        };
    
        var firstResponse = await client.PostAsJsonAsync(
            "/api/accounts", firstRequest);
    
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
    
        var duplicateRequest = new
        {
            owner = "Nikola",
            initialBalance = 2000m
        };
    
        var duplicateResponse = await client.PostAsJsonAsync(
            "/api/accounts", duplicateRequest);
    
        Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task GetAccount_WhenAccountExists_ReturnsOk()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var createResponse = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Nikola", initialBalance = 7500m });
    
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
    
        var response = await client.GetAsync("/api/accounts/Nikola");
    
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    
        var account = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Nikola", account.GetProperty("owner").GetString());
        Assert.Equal(7500m, account.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task GetAccount_WhenAccountDoesNotExist_ReturnsNotFound()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.GetAsync("/api/accounts/Unknown");
    
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAccount_IsCaseInsensitive()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var createResponse = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Nikola", initialBalance = 7500m });
    
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
    
        var response = await client.GetAsync("/api/accounts/nikola");
    
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBalance_WhenAccountExists_ReturnsOk()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var createResponse = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Nikola", initialBalance = 1000m });
    
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
    
        var updateResponse = await client.PutAsJsonAsync(
            "/api/accounts/Nikola",
            new { newBalance = 2500m });
    
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
    
        var account = await updateResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2500m, account.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task UpdateBalance_WhenAccountDoesNotExist_ReturnsNotFound()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.PutAsJsonAsync(
            "/api/accounts/Unknown",
            new { newBalance = 2500m });
    
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAccount_WhenAccountDoesNotExist_ReturnsNotFound()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.DeleteAsync("/api/accounts/Unknown");
    
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetTotalBalance_ReturnsSumOfAllAccounts()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var firstResponse = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Nikola", initialBalance = 1000m });
    
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
    
        var secondResponse = await client.PostAsJsonAsync(
            "/api/accounts",
            new { owner = "Ana", initialBalance = 2500m });
    
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
    
        var response = await client.GetAsync(
            "/api/accounts/total-balance");
    
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    
        var total = await response.Content.ReadFromJsonAsync<decimal>();
    
        Assert.Equal(3500m, total);
    }

    [Fact]
    public async Task CreateAccount_WithShortOwner_ReturnsBadRequest()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts",
            new
            {
                owner = "A",
                initialBalance = 1000m
            });
    
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateAccount_WithExcessiveBalance_ReturnsBadRequest()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts",
            new
            {
                owner = "Nikola",
                initialBalance = 1000000001m
            });
    
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateAccount_WithShortOwner_ReturnsValidationErrors()
    {
        using var factory = new BankApiFactory();
        await factory.InitializeDatabaseAsync();
        using var client = TestJwtTokens.CreateAdminClient(factory);
    
        var response = await client.PostAsJsonAsync(
            "/api/accounts",
            new
            {
                owner = "A",
                initialBalance = 1000m
            });
    
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    
        var content = await response.Content.ReadAsStringAsync();
    
        using var json = JsonDocument.Parse(content);
    
        Assert.True(
            json.RootElement.TryGetProperty("errors", out var errors));
    
        Assert.True(
            errors.TryGetProperty("Owner", out var ownerErrors) ||
            errors.TryGetProperty("owner", out ownerErrors));
    
        Assert.True(ownerErrors.GetArrayLength() > 0);
    }
}
