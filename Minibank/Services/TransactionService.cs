using Microsoft.EntityFrameworkCore;
using MiniBank.Data;
using MiniBank.Helpers;
using MiniBank.Models;

namespace MiniBank.Services;

public class TransactionService
{
    private readonly ApplicationDbContext _context;

    public TransactionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Deposit(Card card, decimal amount)
    {
        if (amount <= 0) throw new BankException("Amount must be greater than zero");

        card.Balance += amount;
        Add(card.AccountId, amount, "DepositToCard");
        await _context.SaveChangesAsync();
    }

    public async Task Transfer(Card from, Card to, decimal amount)
    {
        // Without this check a negative amount would take money from the other card
        if (amount <= 0) throw new BankException("Amount must be greater than zero");
        if (from.Id == to.Id) throw new BankException("Cannot transfer to the same card");
        if (from.Balance < amount) throw new BankException("Insufficient funds");

        from.Balance -= amount;
        to.Balance += amount;
        Add(from.AccountId, -amount, "CardTransferSent");
        Add(to.AccountId, amount, "CardTransferReceived");

        // One SaveChanges: either everything is saved or nothing
        await _context.SaveChangesAsync();
    }

    public async Task<List<Transaction>> GetByAccount(Guid accountId) =>
        await _context.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();

    private void Add(Guid accountId, decimal amount, string type) =>
        _context.Transactions.Add(new Transaction { AccountId = accountId, Amount = amount, Type = type });
}
