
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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;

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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;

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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;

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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;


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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;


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
        var (context, connection) = await TestDbFactory.CreateAsync();

        await using var _ = connection;
        await using var db = context;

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
    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(2500)]
    [InlineData(10000)]
    public void BankAccount_ValidInitialBalance_SetsBalance(decimal initialBalance)
    {
        // Arrange & Act
        var account = new BankAccount("Marko", initialBalance);

        // Assert
        Assert.Equal(initialBalance, account.Balance);
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(-2500)]
    public void BankAccount_NegativeInitialBalance_ThrowsException(decimal negativeBalance)
    {

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
           new BankAccount("Marko", negativeBalance));
    }
    public static IEnumerable<object[]> ValidAccounts =>
    new List<object[]>
    {
        new object[] { "Marko", 1000m },
        new object[] { "Ana", 2500m },
        new object[] { "Petar", 5000m }
    };

    [Theory]
    [MemberData(nameof(ValidAccounts))]
    public void BankAccount_ValidData_CreatesAccount(
        string owner, decimal balance)
    {
        var account = new BankAccount(owner, balance);

        Assert.Equal(owner, account.Owner);
        Assert.Equal(balance, account.Balance);
    }
    public static IEnumerable<object[]> ValidDeposits =>
    new List<object[]>
    {
        new object[] { 1000m, 500m, 1500m },
        new object[] { 2500m, 1000m, 3500m },
        new object[] { 0m, 750m, 750m }
    };
    [Theory]
    [MemberData(nameof(ValidDeposits))]
    public void BankAccount_ValidDeposit_SetsBalance(
        decimal initialBalance, decimal depositAmount, decimal expectedBalance)
    {
        var account = new BankAccount("Marko", initialBalance);

        account.Deposit(depositAmount);

        Assert.Equal(expectedBalance, account.Balance);

    }
    public static IEnumerable<object[]> InvalidDeposits =>
    new List<object[]>
    {
        new object[] { 0m, 1000m },
        new object[] { -100m, 1000m },
        new object[] { -500m, 1000m }
    };
    [Theory]
    [MemberData(nameof(InvalidDeposits))]
    public void BankAccount_InvalidDeposit_ThrowsException(
        decimal depositAmount, decimal expectedBalance)
    {
        var account = new BankAccount("Marko", 1000m);

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(depositAmount));
        Assert.Equal(expectedBalance, account.Balance);
    }

    public static IEnumerable<object[]> InvalidWithdrawals =>
            new List<object[]>
            {
                new object[] { 0m, 1000m },
                new object[] { -100m, 1000m },
                new object[] { -500m, 1000m }
            };
    [Theory]
    [MemberData(nameof(InvalidWithdrawals))]
    public void BankAccount_InvalidWithdrawal_ThrowsException(
        decimal withdrawalAmount, decimal expectedBalance)
    {
        var account = new BankAccount("Marko", 1000m);

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(withdrawalAmount));
        Assert.Equal(expectedBalance, account.Balance);
    }

    public static IEnumerable<object[]> InsufficientFunds =>
            new List<object[]>
            {
                new object[] { 1000m, 1500m, 1000m },
                new object[] { 500m, 501m, 500m },
                new object[] { 0m, 100m, 0m }
            };
    [Theory]
    [MemberData(nameof(InsufficientFunds))]
    public void BankAccount_InsufficientFunds_ThrowsException(decimal initialBalance, decimal withdrawalAmount, decimal expectedBalance)
    {

        var account = new BankAccount("Marko", initialBalance);
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(withdrawalAmount));
        Assert.Equal(expectedBalance, account.Balance);

    }
    public static IEnumerable<object[]> InvalidOwner =>
            new List<object[]>
            {
                new object[] { null },
                new object[] { "" },
                new object[] { "   " }
            };
    [Theory]
    [MemberData(nameof(InvalidOwner))]
    public void BankAccount_InvalidOwner_ThrowsArgumentException(string? owner)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new BankAccount(owner!, 1000m));

        Assert.Equal("owner", exception.ParamName);
    }
}