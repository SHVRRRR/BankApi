
using BankApi.Data;
using BankApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace BankApi.Services;

public class AccountService : IAccountService
{
    private readonly BankDbContext _context;
    private readonly ILogger<AccountService> _logger;

   public AccountService(
    BankDbContext context,
    ILogger<AccountService> logger)
{
    _context = context;
    _logger = logger;
}

    public async Task<List<BankAccount>> GetAllAccountsAsync()
    {
        _logger.LogInformation("Retrieving all bank accounts.");

        var accounts = await _context.Accounts.ToListAsync();

        _logger.LogInformation(
            "Retrieved {Count} bank accounts.",
            accounts.Count);

        return accounts;
    }
    public async Task<BankAccount?> FindAccountAsync(string owner)
    {
        var account = await _context.Accounts.FirstOrDefaultAsync(
            a => a.Owner.ToLower() == owner.ToLower());

        if (account is null)
        {
            _logger.LogWarning(
                "Account lookup failed. No account found for {Owner}.",
                owner);
        }

        return account;
    }

    public async Task AddAccountAsync(BankAccount account)
    {
        bool ownerExists = await _context.Accounts
            .AnyAsync(a => a.Owner.ToLower() == account.Owner.ToLower());

        if (ownerExists)
        {
            throw new ArgumentException(
                $"An account for owner '{account.Owner}' already exists.",
                nameof(account));
        }

        _logger.LogInformation(
            "Creating bank account for {Owner}.",
            account.Owner);

        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Bank account created successfully with ID {AccountId}.",
            account.Id);
    }

    public async Task<bool> UpdateBalanceAsync(
        string owner,
        decimal newBalance)
    {
        var account = await FindAccountAsync(owner);

        if (account is null)
        {
            return false;
        }

        if (newBalance < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newBalance),
                "Balance cannot be negative.");
        }

        decimal difference = newBalance - account.Balance;

        if (difference > 0)
        {
            account.Deposit(difference);
        }
        else if (difference < 0)
        {
            account.Withdraw(-difference);
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAccountAsync(string owner)
    {
        var account = await FindAccountAsync(owner);

        if (account is null)
        {
            return false;
        }

        _context.Accounts.Remove(account);
        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<decimal> GetTotalBalanceAsync()
    {
        _logger.LogInformation(
            "Calculating total balance across all accounts.");

        decimal total = await _context.Accounts
            .SumAsync(a => a.Balance);

        _logger.LogInformation(
            "Total balance calculated: {TotalBalance}.",
            total);

        return total;
    }
}
