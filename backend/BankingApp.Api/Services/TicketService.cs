using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// Support tickets: a customer raises a ticket, then the customer and agents chat on it.
public class TicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TicketDetailResponse> CreateAsync(int customerId, CreateTicketRequest request)
    {
        var ticket = new SupportTicket
        {
            UserId = customerId,
            Subject = request.Subject.Trim(),
            Messages =
            {
                new TicketMessage
                {
                    SenderUserId = customerId,
                    SenderRole = UserRole.Customer,
                    Message = request.Message.Trim()
                }
            }
        };

        _db.SupportTickets.Add(ticket);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(ticket.Id, customerId, isAgent: false);
    }

    // Agents see every ticket; customers see only their own. Most recent activity first.
    public async Task<List<TicketResponse>> GetListAsync(int userId, bool isAgent)
    {
        var query = BaseQuery();
        if (!isAgent)
            query = query.Where(t => t.UserId == userId);

        var tickets = await query.ToListAsync();
        return tickets
            .Select(ToResponse)
            .OrderByDescending(t => t.LastMessageAt)
            .ToList();
    }

    public async Task<TicketDetailResponse> GetByIdAsync(int id, int userId, bool isAgent)
    {
        var ticket = await FindForUserAsync(id, userId, isAgent);

        var detail = new TicketDetailResponse();
        CopyResponse(ticket, detail);
        detail.Messages = ticket.Messages
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .Select(m => new TicketMessageResponse
            {
                Id = m.Id,
                SenderUserId = m.SenderUserId,
                SenderRole = m.SenderRole,
                SenderName = SenderName(m),
                Message = m.Message,
                CreatedAt = m.CreatedAt
            })
            .ToList();
        return detail;
    }

    // A reply from the customer who owns the ticket, or from an agent.
    public async Task<TicketDetailResponse> AddMessageAsync(int id, int userId, bool isAgent, AddMessageRequest request)
    {
        var ticket = await FindForUserAsync(id, userId, isAgent);

        _db.TicketMessages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            SenderUserId = userId,
            SenderRole = isAgent ? UserRole.Agent : UserRole.Customer,
            Message = request.Message.Trim()
        });
        await _db.SaveChangesAsync();

        return await GetByIdAsync(id, userId, isAgent);
    }

    private async Task<SupportTicket> FindForUserAsync(int id, int userId, bool isAgent)
    {
        var ticket = await BaseQuery().FirstOrDefaultAsync(t => t.Id == id);

        // "Not found" (not "forbidden") for someone else's ticket, so ids can't be probed.
        if (ticket == null || (!isAgent && ticket.UserId != userId))
            throw new AppException("Ticket not found.", StatusCodes.Status404NotFound);

        return ticket;
    }

    private IQueryable<SupportTicket> BaseQuery() =>
        _db.SupportTickets
            .Include(t => t.User).ThenInclude(u => u!.Profile)
            .Include(t => t.Messages).ThenInclude(m => m.SenderUser).ThenInclude(u => u!.Profile);

    public static string ReferenceNo(int id) => $"TCK-{id:D4}";

    // Customers keep their name in the profile; agents have it on the user.
    private static string SenderName(TicketMessage m) =>
        m.SenderRole == UserRole.Agent
            ? m.SenderUser?.FullName ?? "Support agent"
            : m.SenderUser?.Profile?.FullName ?? m.SenderUser?.Email ?? "Customer";

    private static TicketResponse ToResponse(SupportTicket t)
    {
        var response = new TicketResponse();
        CopyResponse(t, response);
        return response;
    }

    private static void CopyResponse(SupportTicket t, TicketResponse target)
    {
        target.Id = t.Id;
        target.ReferenceNo = ReferenceNo(t.Id);
        target.Subject = t.Subject;
        target.CustomerEmail = t.User!.Email;
        target.CustomerName = t.User.Profile?.FullName;
        target.CreatedAt = t.CreatedAt;
        target.LastMessageAt = t.Messages.Count > 0 ? t.Messages.Max(m => m.CreatedAt) : t.CreatedAt;
    }
}
