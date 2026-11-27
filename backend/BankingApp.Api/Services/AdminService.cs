using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// Admin-only actions on agent accounts: list them and create new ones.
public class AdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<AgentResponse>> GetAgentsAsync()
    {
        return await _db.Users
            .Where(u => u.Role == UserRole.Agent)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => ToResponse(u))
            .ToListAsync();
    }

    // Agents can't sign up themselves; an admin creates them with a temporary password.
    public async Task<AgentResponse> CreateAgentAsync(CreateAgentRequest request)
    {
        var email = AuthService.NormalizeEmail(request.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email))
            throw new AppException("An account with this email already exists.", StatusCodes.Status409Conflict);

        var agent = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.TemporaryPassword),
            Role = UserRole.Agent
        };

        _db.Users.Add(agent);
        await _db.SaveChangesAsync();
        return ToResponse(agent);
    }

    private static AgentResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        FullName = user.FullName,
        CreatedAt = user.CreatedAt
    };
}
