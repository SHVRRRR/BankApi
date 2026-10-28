using BankApi.DTOs;
using BankApi.Models;
using BankApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _accountService.GetAllAccountsAsync();
        return Ok(accounts);
    }

    
    [HttpGet("{owner}")]
    public async Task<IActionResult> GetAccount(string owner)
    {
        var account = await _accountService.FindAccountAsync(owner);

        if (account is null)
        {
            return NotFound();
        }

        return Ok(account);
    }

    [HttpGet("total-balance")]
    public async Task<IActionResult> GetTotalBalance()
    {
        var total = await _accountService.GetTotalBalanceAsync();
        return Ok(total);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> CreateAccount(
        CreateAccountRequest request)
    {
        try
        {
            var account = new BankAccount(
                request.Owner,
                request.InitialBalance);

            await _accountService.AddAccountAsync(account);

            return CreatedAtAction(
                nameof(GetAccount),
                new { owner = account.Owner },
                account);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    [HttpPut("{owner}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateBalance(
    string owner,
    UpdateBalanceRequest request)
    {
        try
        {
            bool updated = await _accountService.UpdateBalanceAsync(
                owner,
                request.NewBalance);

            if (!updated)
            {
                return NotFound();
            }

            return Ok(new
            {
                Owner = owner,
                Balance = request.NewBalance
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{owner}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteAccount(string owner)
    {
        bool deleted = await _accountService.DeleteAccountAsync(owner);

        if (!deleted)
            return NotFound(new { error = "Account not found" });

        return NoContent();
    }
}
