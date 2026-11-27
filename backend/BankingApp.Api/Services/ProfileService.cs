using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// Reading and saving the logged-in customer's profile.
public class ProfileService
{
    private readonly AppDbContext _db;

    public ProfileService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProfileResponse> GetAsync(int userId)
    {
        var user = await _db.Users
            .Include(u => u.Profile)
            .FirstAsync(u => u.Id == userId);

        return ToResponse(user);
    }

    // Creates the profile the first time, updates it after that.
    public async Task<ProfileResponse> SaveAsync(int userId, SaveProfileRequest request)
    {
        if (request.DateOfBirth > DateOnly.FromDateTime(DateTime.Today.AddYears(-18)))
            throw new AppException("You must be at least 18 years old.");

        var user = await _db.Users
            .Include(u => u.Profile)
            .FirstAsync(u => u.Id == userId);

        if (user.Profile == null)
        {
            user.Profile = new CustomerProfile { UserId = userId };
        }

        user.Profile.FullName = request.FullName.Trim();
        user.Profile.Phone = request.Phone.Trim();
        user.Profile.DateOfBirth = request.DateOfBirth;
        user.Profile.Address = request.Address.Trim();

        await _db.SaveChangesAsync();
        return ToResponse(user);
    }

    private static ProfileResponse ToResponse(User user) => new()
    {
        Email = user.Email,
        FullName = user.Profile?.FullName,
        Phone = user.Profile?.Phone,
        DateOfBirth = user.Profile?.DateOfBirth,
        Address = user.Profile?.Address,
        IsComplete = user.Profile != null
    };
}
