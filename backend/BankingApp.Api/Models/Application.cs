namespace BankingApp.Api.Models;

// A customer's application for a product. Shown in the UI as SB-APP-{Id}.
public class Application
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }

    // Loan amount, card limit or deposit amount. Empty for a savings account.
    public decimal? Amount { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    // Admin's comment, e.g. the reason for rejection. Shown to the customer.
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Product? Product { get; set; }
}
