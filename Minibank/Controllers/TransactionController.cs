using Microsoft.AspNetCore.Mvc;
using MiniBank.Services;

namespace MiniBank.Controllers;

public class TransactionController : BankControllerBase
{
    private readonly AccountService _accountService;
    private readonly TransactionService _transactionService;
    private readonly CardService _cardService;

    public TransactionController(AccountService accountService, TransactionService transactionService, CardService cardService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
        _cardService = cardService;
    }

    // Adds money to the user's own card
    [HttpPost("deposit/card/{cardId}")]
    public async Task<IActionResult> DepositToCard(Guid cardId, [FromQuery] decimal amount)
    {
        var card = await _cardService.GetById(cardId);
        if (card == null) return NotFound();
        if (await _accountService.GetForUser(card.AccountId, CurrentUserId) == null) return NotFound();

        await _transactionService.Deposit(card, amount);
        return Ok(card);
    }

    // Money can be sent to anyone's card, but only from the user's own card
    [HttpPost("transfer/card")]
    public async Task<IActionResult> TransferCard(Guid fromCardId, Guid toCardId, [FromQuery] decimal amount)
    {
        var fromCard = await _cardService.GetById(fromCardId);
        var toCard = await _cardService.GetById(toCardId);
        if (fromCard == null || toCard == null) return NotFound();

        var fromAccount = await _accountService.GetForUser(fromCard.AccountId, CurrentUserId);
        var toAccount = await _accountService.GetById(toCard.AccountId);
        if (fromAccount == null || toAccount == null) return NotFound();

        if (fromAccount.Currency != toAccount.Currency)
            return BadRequest(new { error = "Cards must have the same currency" });

        await _transactionService.Transfer(fromCard, toCard, amount);

        // The other person's card balance is private, so only the sender's card is returned
        return Ok(fromCard);
    }

    [HttpGet("{accountId}")]
    public async Task<IActionResult> History(Guid accountId)
    {
        if (await _accountService.GetForUser(accountId, CurrentUserId) == null) return NotFound();

        return Ok(await _transactionService.GetByAccount(accountId));
    }
}
