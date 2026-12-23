using MiniBank.DTOs;
using MiniBank.Models;

namespace MiniBank.Services;

public interface IUserService
{
    Task<User> Create(RegisterDto dto);
    Task<User?> GetById(Guid id);
    Task<User?> GetByUsername(string username);
    bool VerifyPassword(User user, string password);
}
