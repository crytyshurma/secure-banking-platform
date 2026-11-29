using System.ComponentModel.DataAnnotations;
using BankingApp.Api.Models;

namespace BankingApp.Api.Dtos;

public class CreateTicketRequest
{
    [Required, MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    // The first message of the conversation.
    [Required, MaxLength(4000)]
    public string Message { get; set; } = string.Empty;
}

public class AddMessageRequest
{
    [Required, MaxLength(4000)]
    public string Message { get; set; } = string.Empty;
}

// One row in the customer's ticket list or the agent's queue.
public class TicketResponse
{
    public int Id { get; set; }
    public string ReferenceNo { get; set; } = string.Empty;   // e.g. TCK-0012
    public string Subject { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastMessageAt { get; set; }
}

// A ticket with its whole conversation.
public class TicketDetailResponse : TicketResponse
{
    public List<TicketMessageResponse> Messages { get; set; } = new();
}

public class TicketMessageResponse
{
    public int Id { get; set; }
    public int SenderUserId { get; set; }
    public UserRole SenderRole { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
