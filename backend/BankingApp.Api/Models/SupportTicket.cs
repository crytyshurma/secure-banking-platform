namespace BankingApp.Api.Models;

// A support request raised by a customer. Shown in the UI as TCK-{Id}.
public class SupportTicket
{
    public int Id { get; set; }

    // The customer who raised the ticket.
    public int UserId { get; set; }

    public string Subject { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public List<TicketMessage> Messages { get; set; } = new();
}
