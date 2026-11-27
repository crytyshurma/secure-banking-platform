using System.ComponentModel.DataAnnotations;

namespace BankingApp.Api.Dtos;

public class AgentResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAgentRequest
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message)]
    public string TemporaryPassword { get; set; } = string.Empty;
}
