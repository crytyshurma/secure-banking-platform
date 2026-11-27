using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;

namespace BankingApp.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task Register_CreatesCustomer_WithHashedPassword()
    {
        using var db = TestData.CreateDb();
        var service = new AuthService(db, TestData.CreateConfig());

        var result = await service.RegisterAsync(new RegisterRequest { Email = " Priya@Example.com ", Password = "secret123" });

        var user = db.Users.Single();
        Assert.Equal("priya@example.com", user.Email);           // trimmed + lower-case
        Assert.Equal(UserRole.Customer, user.Role);               // always a customer
        Assert.NotEqual("secret123", user.PasswordHash);          // never stored as plain text
        Assert.False(string.IsNullOrEmpty(result.Token));
    }

    [Fact]
    public async Task Register_SameEmailTwice_Fails()
    {
        using var db = TestData.CreateDb();
        var service = new AuthService(db, TestData.CreateConfig());
        await service.RegisterAsync(new RegisterRequest { Email = "a@example.com", Password = "secret123" });

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.RegisterAsync(new RegisterRequest { Email = "A@example.com", Password = "secret123" }));

        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsTokenAndRole()
    {
        using var db = TestData.CreateDb();
        var service = new AuthService(db, TestData.CreateConfig());
        await service.RegisterAsync(new RegisterRequest { Email = "a@example.com", Password = "secret123" });

        var result = await service.LoginAsync(new LoginRequest { Email = "a@example.com", Password = "secret123" });

        Assert.Equal(UserRole.Customer, result.Role);
        Assert.False(string.IsNullOrEmpty(result.Token));
    }

    [Fact]
    public async Task Login_WithWrongPassword_Fails()
    {
        using var db = TestData.CreateDb();
        var service = new AuthService(db, TestData.CreateConfig());
        await service.RegisterAsync(new RegisterRequest { Email = "a@example.com", Password = "secret123" });

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.LoginAsync(new LoginRequest { Email = "a@example.com", Password = "wrong1234" }));

        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task Login_DeactivatedUser_Fails()
    {
        using var db = TestData.CreateDb();
        var service = new AuthService(db, TestData.CreateConfig());
        await service.RegisterAsync(new RegisterRequest { Email = "a@example.com", Password = "secret123" });
        db.Users.Single().IsActive = false;
        await db.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.LoginAsync(new LoginRequest { Email = "a@example.com", Password = "secret123" }));

        Assert.Equal(403, ex.StatusCode);
    }
}
