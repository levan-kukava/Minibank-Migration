using System.ComponentModel.DataAnnotations;

namespace MiniBank.DTOs;

public class RegisterDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    [Required] public string Username { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\d{11}$", ErrorMessage = "ID number must have 11 digits")]
    public string IdNumber { get; set; } = string.Empty;

    [Required] public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    [Required] public string City { get; set; } = string.Empty;
}
