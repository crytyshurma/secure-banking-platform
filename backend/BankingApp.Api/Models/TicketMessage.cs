namespace BankingApp.Api.Models;

// One message in a ticket conversation, written by the customer or an agent.
public class TicketMessage
{
    public int Id { get; set; }
    public int TicketId { get; set; }

    // Who wrote it. Used to show the agent's name ("Neha · SecureBank Support").
    public int SenderUserId { get; set; }

    // Customer or Agent. Decides which side of the chat the message appears on.
    public UserRole SenderRole { get; set; }

    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public SupportTicket? Ticket { get; set; }
    public User? SenderUser { get; set; }
}
