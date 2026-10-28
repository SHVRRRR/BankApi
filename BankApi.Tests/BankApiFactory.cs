using BankApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace BankApi.Tests;

public class BankApiFactory : WebApplicationFactory<Program>
{
    public static readonly byte[] TestJwtKey = new byte[32];

    private readonly SqliteConnection _connection;

    public BankApiFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Provide the JWT key before Program.cs reads configuration.
        builder.UseSetting(
            "Jwt:Key",
            Convert.ToBase64String(TestJwtKey));

        builder.ConfigureServices(services =>
        {
            // Register our test-only controller.
            services.AddControllers()
                .PartManager.ApplicationParts.Add(
                    new AssemblyPart(
                        typeof(ThrowingController).Assembly));

            // Replace the real database with in-memory SQLite.
            services.RemoveAll<DbContextOptions<BankDbContext>>();
            services.RemoveAll<BankDbContext>();

            services.AddDbContext<BankDbContext>(options =>
                options.UseSqlite(_connection));

            // Configure JWT validation with our test key.
            services.PostConfigure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme,
                options =>
                {
                    options.TokenValidationParameters.IssuerSigningKey =
                        new SymmetricSecurityKey(TestJwtKey);
                });
        });
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<BankDbContext>();

        await db.Database.EnsureCreatedAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}