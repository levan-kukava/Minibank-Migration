using MiniBank.Models;
using MiniBank.Data;
using MiniBank.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace MiniBank.Services;

public class CardService
{
    private readonly ApplicationDbContext _context;

    public CardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Card> Order(Guid accountId, string cardType, DateTime birthDate)
    {
        if (await _context.Cards.AnyAsync(c => c.AccountId == accountId))
            throw new BankException("Account already has a card");

        if (!new[] { "Mastercard", "Visa", "American Express" }.Contains(cardType))
            throw new BankException("Invalid card type");

        var age = GetAge(birthDate);
        string category = age switch
        {
            >= 18 and <= 23 => "Student",
            >= 6 and < 18 => "Pupil",
            >= 18 => "Regular",
            _ => throw new BankException("Age not eligible")
        };

        var card = new Card
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            CardType = cardType,
            CardCategory = category,
            CardNumber = GenerateCardNumber(),
            ExpiryDate = DateTime.UtcNow.AddYears(4),
            IsActive = true,
            Balance = 0
        };

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();
        return card;
    }

    public async Task<Card?> GetByAccount(Guid accountId) =>
        await _context.Cards.FirstOrDefaultAsync(c => c.AccountId == accountId);

    public async Task<Card?> GetById(Guid cardId) =>
        await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);

    private static string GenerateCardNumber() =>
        string.Concat(Enumerable.Range(0, 16).Select(_ => RandomNumberGenerator.GetInt32(0, 10)));

    private int GetAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }
}