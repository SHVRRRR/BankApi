
using BankApi.Data;
using BankApi.Models;
using BankApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BankApi.Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task UpdateBalanceAsync_NegativeBalance_ThrowsAndPreservesBalance()
    {
        // Arrange: Create an isolated SQLite database
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new BankDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var account = new BankAccount("Marko", 1000m);

        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        var service = new AccountService(
            context,
            NullLogger<AccountService>.Instance
        );

        // Act & Assert: Negative balances must be rejected
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.UpdateBalanceAsync("Marko", -500m)
        );

        // Verify the original balance is preserved
        context.ChangeTracker.Clear();

        var savedAccount = await context.Accounts
            .SingleAsync(a => a.Owner == "Marko");

        Assert.Equal(1000m, savedAccount.Balance);
    }
}
