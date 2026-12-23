using MiniBank.Data;
using MiniBank.Helpers;
using MiniBank.Models;

namespace MiniBank.Services;

public class ExchangeService
{
    // Fixed example rates: how much of each currency 1 GEL buys
    private static readonly Dictionary<string, decimal> Rates = new()
    {
        ["USD"] = 0.37m,
        ["EUR"] = 0.34m,
        ["RUB"] = 34.50m
    };

    private readonly ApplicationDbContext _context;

    public ExchangeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> Exchange(Account from, Account to, decimal amount)
    {
        if (from.Currency != "GEL")
            throw new BankException("Exchange works only from a GEL account");
        if (!Rates.TryGetValue(to.Currency, out var rate))
            throw new BankException("Choose a USD, EUR or RUB account to receive the money");
        if (amount <= 0)
            throw new BankException("Amount must be greater than zero");
        if (from.Balance < amount)
            throw new BankException("Insufficient funds");

        var converted = Math.Round(amount * rate, 2);

        from.Balance -= amount;
        to.Balance += converted;
        await _context.SaveChangesAsync();

        return converted;
    }
}
