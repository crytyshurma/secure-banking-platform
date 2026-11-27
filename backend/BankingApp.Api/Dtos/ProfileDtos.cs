using System.ComponentModel.DataAnnotations;

namespace BankingApp.Api.Dtos;

// Returned by GET /api/profile. Fields are empty until the customer saves a profile.
public class ProfileResponse
{
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public bool IsComplete { get; set; }
}

public class SaveProfileRequest
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [RegularExpression(@"^[0-9+\- ]{8,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required, MaxLength(500)]
    public string Address { get; set; } = string.Empty;
}
