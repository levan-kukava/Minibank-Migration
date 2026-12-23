using MiniBank.Models;
using MiniBank.Data;
using MiniBank.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Services;

public class LoanService
{
    private readonly ApplicationDbContext _context;

    public LoanService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Loan> Apply(Account account, decimal salary)
    {
        if (salary < 100)
            throw new BankException("Salary too low for loan");

        if (await _context.Loans.AnyAsync(l => l.AccountId == account.Id))
            throw new BankException("Loan already exists");

        decimal approvedAmount = salary switch
        {
            >= 100m and <= 200m => 50m,
            > 200m and <= 500m => 250m,
            > 500m and <= 1000m => 2500m,
            _ => throw new BankException("Salary limit exceeded")
        };

        var loan = new Loan
        {
            AccountId = account.Id,
            Salary = salary,
            ApprovedAmount = approvedAmount,
            CreatedAt = DateTime.UtcNow
        };

        // The loan and the new balance are saved together
        account.Balance += approvedAmount;
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan?> GetByAccount(Guid accountId)
    {
        return await _context.Loans.FirstOrDefaultAsync(l => l.AccountId == accountId);
    }
}