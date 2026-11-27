using System.ComponentModel.DataAnnotations;
using BankingApp.Api.Models;

namespace BankingApp.Api.Dtos;

// Password rule used everywhere: at least 8 characters, with a letter and a number.
public static class PasswordRule
{
    public const string Pattern = @"^(?=.*[A-Za-z])(?=.*\d).{8,}$";
    public const string Message = "Password must be at least 8 characters, with a letter and a number.";
}

public class RegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

// What the React app keeps after logging in.
public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? FullName { get; set; }
}
