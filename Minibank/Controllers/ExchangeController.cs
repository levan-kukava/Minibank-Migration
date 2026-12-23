using Microsoft.AspNetCore.Mvc;
using MiniBank.Services;

namespace MiniBank.Controllers;

public class ExchangeController : BankControllerBase
{
    private readonly AccountService _accountService;
    private readonly ExchangeService _exchangeService;

    public ExchangeController(AccountService accountService, ExchangeService exchangeService)
    {
        _accountService = accountService;
        _exchangeService = exchangeService;
    }

    // Moves money from a GEL account to the user's own account in another currency
    [HttpPost]
    public async Task<IActionResult> Exchange(Guid fromAccountId, Guid toAccountId, decimal amount)
    {
        var from = await _accountService.GetForUser(fromAccountId, CurrentUserId);
        var to = await _accountService.GetForUser(toAccountId, CurrentUserId);
        if (from == null || to == null) return NotFound();

        var converted = await _exchangeService.Exchange(from, to, amount);

        return Ok(new
        {
            From = from.Currency,
            To = to.Currency,
            Amount = amount,
            ConvertedAmount = converted
        });
    }
}
