using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// Admin-only actions on user accounts: list users, create agents, activate/deactivate.
public class AdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserResponse>> GetUsersAsync(UserRole? role)
    {
        var query = _db.Users.AsQueryable();
        if (role != null)
            query = query.Where(u => u.Role == role);

        return await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => ToResponse(u))
            .ToListAsync();
    }

    // Agents can't sign up themselves; an admin creates them with a temporary password.
    public async Task<UserResponse> CreateAgentAsync(CreateAgentRequest request)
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

    public async Task<UserResponse> SetActiveAsync(int userId, bool isActive)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new AppException("User not found.", StatusCodes.Status404NotFound);

        // Protects against an admin locking every admin out of the system.
        if (user.Role == UserRole.Admin)
            throw new AppException("Admin accounts can't be deactivated here.");

        user.IsActive = isActive;
        await _db.SaveChangesAsync();
        return ToResponse(user);
    }

    private static UserResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        FullName = user.FullName,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
