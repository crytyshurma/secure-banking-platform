namespace BankingApp.Api.Models;

// A login account. Every person who signs in (customer, agent or admin) is a User.
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    // Used for staff (agents/admins). Customers keep their name in CustomerProfile.
    public string? FullName { get; set; }

    // Inactive users cannot log in (an admin can deactivate agents).
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public CustomerProfile? Profile { get; set; }
}
