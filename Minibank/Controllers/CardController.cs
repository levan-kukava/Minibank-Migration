using Microsoft.AspNetCore.Mvc;
using MiniBank.Services;

namespace MiniBank.Controllers;

public class CardController : BankControllerBase
{
    private readonly CardService _cardService;
    private readonly AccountService _accountService;
    private readonly IUserService _userService;

    public CardController(CardService cardService, AccountService accountService, IUserService userService)
    {
        _cardService = cardService;
        _accountService = accountService;
        _userService = userService;
    }

    [HttpPost("order")]
    public async Task<IActionResult> Order(Guid accountId, string cardType)
    {
        var account = await _accountService.GetForUser(accountId, CurrentUserId);
        var user = await _userService.GetById(CurrentUserId);
        if (account == null || user == null) return NotFound();

        var card = await _cardService.Order(accountId, cardType, user.DateOfBirth);
        return Ok(card);
    }

    [HttpGet("{accountId}")]
    public async Task<IActionResult> Get(Guid accountId)
    {
        if (await _accountService.GetForUser(accountId, CurrentUserId) == null) return NotFound();

        var card = await _cardService.GetByAccount(accountId);
        return card == null ? NotFound() : Ok(card);
    }
}
