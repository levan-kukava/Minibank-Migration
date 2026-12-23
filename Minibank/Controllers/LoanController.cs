using Microsoft.AspNetCore.Mvc;
using MiniBank.Services;

namespace MiniBank.Controllers;

public class LoanController : BankControllerBase
{
    private readonly LoanService _loanService;
    private readonly AccountService _accountService;

    public LoanController(LoanService loanService, AccountService accountService)
    {
        _loanService = loanService;
        _accountService = accountService;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> Apply(Guid accountId, decimal salary)
    {
        var account = await _accountService.GetForUser(accountId, CurrentUserId);
        if (account == null) return NotFound();

        var loan = await _loanService.Apply(account, salary);
        return Ok(loan);
    }

    [HttpGet("{accountId}")]
    public async Task<IActionResult> Get(Guid accountId)
    {
        if (await _accountService.GetForUser(accountId, CurrentUserId) == null) return NotFound();

        var loan = await _loanService.GetByAccount(accountId);
        return loan == null ? NotFound() : Ok(loan);
    }
}
