using Microsoft.EntityFrameworkCore;
using MiniBank.Data;
using MiniBank.Helpers;
using MiniBank.Models;

namespace MiniBank.Services;

public class AccountService
{
    private static readonly string[] Currencies = { "GEL", "USD", "EUR", "RUB" };

    private readonly ApplicationDbContext _context;

    public AccountService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Account> Create(Guid userId, string name, decimal initialBalance, string currency)
    {
        currency = currency.ToUpper();

        if (initialBalance < 0)
            throw new BankException("Balance cannot be negative");
        if (!Currencies.Contains(currency))
            throw new BankException("Unsupported currency");

        var account = new Account
        {
            UserId = userId,
            Name = name,
            Balance = initialBalance,
            Currency = currency
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();
        return account;
    }

    public async Task<Account?> GetById(Guid id) =>
        await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id);

    // Returns the account only if it belongs to this user
    public async Task<Account?> GetForUser(Guid id, Guid userId) =>
        await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

    public async Task<List<Account>> GetByUser(Guid userId) =>
        await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
}
