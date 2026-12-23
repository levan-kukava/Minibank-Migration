using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniBank.Data;
using MiniBank.DTOs;
using MiniBank.Models;

namespace MiniBank.Services;

public class UserService : IUserService
{
    // Built into ASP.NET Core: adds a random salt and is slow on purpose,
    // so stolen hashes are much harder to crack than plain SHA-256
    private static readonly PasswordHasher<User> Hasher = new();

    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetById(Guid id) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> GetByUsername(string username) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User> Create(RegisterDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            LastName = dto.LastName,
            Username = dto.Username,
            Email = dto.Email,
            IdNumber = dto.IdNumber,
            PhoneNumber = dto.PhoneNumber,
            DateOfBirth = dto.DateOfBirth,
            City = dto.City
        };
        user.Password = Hasher.HashPassword(user, dto.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public bool VerifyPassword(User user, string password) =>
        Hasher.VerifyHashedPassword(user, user.Password, password) != PasswordVerificationResult.Failed;
}
