using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;

namespace BankingApp.Tests;

public class AdminAndProfileServiceTests
{
    [Fact]
    public async Task CreateAgent_CreatesActiveAgent()
    {
        using var db = TestData.CreateDb();
        var service = new AdminService(db);

        var agent = await service.CreateAgentAsync(new CreateAgentRequest
        {
            FullName = "Neha Kapoor",
            Email = "neha@securebank.in",
            TemporaryPassword = "Welcome2026"
        });

        Assert.Equal(UserRole.Agent, agent.Role);
        Assert.True(agent.IsActive);
        Assert.Equal("Neha Kapoor", agent.FullName);
    }

    [Fact]
    public async Task SetActive_OnAdmin_IsNotAllowed()
    {
        using var db = TestData.CreateDb();
        db.Users.Add(new User { Email = "admin@test", PasswordHash = "x", Role = UserRole.Admin });
        await db.SaveChangesAsync();
        var service = new AdminService(db);

        await Assert.ThrowsAsync<AppException>(() =>
            service.SetActiveAsync(db.Users.Single().Id, false));
    }

    [Fact]
    public async Task SaveProfile_CreatesThenUpdates()
    {
        using var db = TestData.CreateDb();
        db.Users.Add(new User { Email = "c@test", PasswordHash = "x", Role = UserRole.Customer });
        await db.SaveChangesAsync();
        var userId = db.Users.Single().Id;
        var service = new ProfileService(db);

        var before = await service.GetAsync(userId);
        Assert.False(before.IsComplete);

        var request = new SaveProfileRequest
        {
            FullName = "Priya Sharma",
            Phone = "+91 98201 45672",
            DateOfBirth = new DateOnly(1994, 3, 14),
            Address = "Mumbai"
        };
        await service.SaveAsync(userId, request);
        request.Phone = "+91 90000 00000";
        var after = await service.SaveAsync(userId, request);

        Assert.True(after.IsComplete);
        Assert.Equal("+91 90000 00000", after.Phone);
        Assert.Single(db.CustomerProfiles);       // updated, not duplicated
    }

    [Fact]
    public async Task SaveProfile_Under18_Fails()
    {
        using var db = TestData.CreateDb();
        db.Users.Add(new User { Email = "c@test", PasswordHash = "x", Role = UserRole.Customer });
        await db.SaveChangesAsync();
        var service = new ProfileService(db);

        await Assert.ThrowsAsync<AppException>(() => service.SaveAsync(db.Users.Single().Id, new SaveProfileRequest
        {
            FullName = "Kid",
            Phone = "+91 98201 45672",
            DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-10)),
            Address = "Mumbai"
        }));
    }
}
