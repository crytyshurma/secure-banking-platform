using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// In-app notifications for customers.
// They are created by ApplicationService and KycService whenever a status changes.
public class NotificationService
{
    private readonly AppDbContext _db;

    public NotificationService(AppDbContext db)
    {
        _db = db;
    }

    // Adds a notification to the database context. It is saved together with the
    // status change (same SaveChanges), so you never get one without the other.
    public static void Add(AppDbContext db, int userId, string message)
    {
        db.Notifications.Add(new Notification { UserId = userId, Message = message });
    }

    // Newest first.
    public async Task<List<NotificationResponse>> GetMyAsync(int userId)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Select(n => new NotificationResponse
            {
                Id = n.Id,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();
    }

    public async Task MarkAllReadAsync(int userId)
    {
        var unread = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in unread)
            notification.IsRead = true;

        await _db.SaveChangesAsync();
    }
}
