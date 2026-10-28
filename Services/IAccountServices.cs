using BankApi.Models;

namespace BankApi.Services;

public interface IAccountService
{
    Task<List<BankAccount>> GetAllAccountsAsync();

    Task<BankAccount?> FindAccountAsync(string owner);

    Task<decimal> GetTotalBalanceAsync();

    Task AddAccountAsync(BankAccount account);

    Task<bool> UpdateBalanceAsync(
        string owner,
        decimal newBalance);

    Task<bool> DeleteAccountAsync(string owner);
}