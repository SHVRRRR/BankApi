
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

    [Fact]
    public async Task UpdateBalanceAsync_LowerBalance_WithdrawsDifference()
    {
        // Arrange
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

        // Act
        bool updated = await service.UpdateBalanceAsync("Marko", 600m);

        // Assert
        Assert.True(updated);

        context.ChangeTracker.Clear();

        var savedAccount = await context.Accounts
            .SingleAsync(a => a.Owner == "Marko");

        Assert.Equal(600m, savedAccount.Balance);
    }
    [Fact]
    public async Task UpdateBalanceAsync_SameBalance_KeepsBalanceUnchanged()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new BankDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var account = new BankAccount("Ana", 2500m);
        context.Accounts.Add(account);
        await context.SaveChangesAsync();
        var service = new AccountService(
           context,
           NullLogger<AccountService>.Instance
       );
        // Act
        bool updated = await service.UpdateBalanceAsync("Ana", 2500m);

        // Assert
        Assert.True(updated);

        // Verify the original balance is preserved
        context.ChangeTracker.Clear();

        var savedAccount = await context.Accounts
            .SingleAsync(a => a.Owner == "Ana");

        Assert.Equal(2500m, savedAccount.Balance);



    }
    [Fact]
    public async Task UpdateBalanceAsync_AccountNotFound_ReturnsFalse()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new BankDbContext(options);
        await context.Database.EnsureCreatedAsync();


        var service = new AccountService(
           context,
           NullLogger<AccountService>.Instance
       );
        // Act
        bool updated = await service.UpdateBalanceAsync("Unknown", 500m);
        // Assert
        Assert.False(updated);
        //verify that no accounts were created
        Assert.Empty(await context.Accounts.ToListAsync());
    }
    [Fact]
    public async Task DeleteAccountAsync_AccountNotFound_ReturnsFalse()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new BankDbContext(options);
        await context.Database.EnsureCreatedAsync();


        var service = new AccountService(
           context,
           NullLogger<AccountService>.Instance
       );
        // Act
        bool deleted = await service.DeleteAccountAsync("Unknown");
        // Assert
        Assert.False(deleted);
        //verify that no accounts were created
        Assert.Empty(await context.Accounts.ToListAsync());

    }
    [Fact]
    public async Task DeleteAccountAsync_ExistingAccount_DeletesFromDatabase()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<BankDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new BankDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var account = new BankAccount("Petar", 5000m);
        context.Accounts.Add(account);
        await context.SaveChangesAsync();
        var service = new AccountService(
           context,
           NullLogger<AccountService>.Instance
       );
        // Act
        bool deleted = await service.DeleteAccountAsync("Petar");
        // Assert
        Assert.True(deleted);
        //verify that the account was deleted  
        context.ChangeTracker.Clear();
        Assert.False(await context.Accounts.AnyAsync(a => a.Owner == "Petar"));


    }

}
