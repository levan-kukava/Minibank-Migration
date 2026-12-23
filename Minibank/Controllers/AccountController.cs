using Microsoft.AspNetCore.Mvc;
using MiniBank.Services;

namespace MiniBank.Controllers;

public class AccountController : BankControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(AccountService accountService) => _accountService = accountService;

    [HttpPost]
    public async Task<IActionResult> Create(string name, decimal initialBalance = 0, string currency = "GEL")
    {
        var account = await _accountService.Create(CurrentUserId, name, initialBalance, currency);
        return Ok(account);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var account = await _accountService.GetForUser(id, CurrentUserId);
        return account == null ? NotFound() : Ok(account);
    }

    [HttpGet("my")]
    public async Task<IActionResult> MyAccounts()
    {
        return Ok(await _accountService.GetByUser(CurrentUserId));
    }
}
