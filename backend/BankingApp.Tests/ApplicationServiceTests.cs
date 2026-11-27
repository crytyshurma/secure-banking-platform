using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;

namespace BankingApp.Tests;

public class ApplicationServiceTests
{
    // Product ids match the seeded products in AppDbContext.
    private const int SavingsAccount = 1;
    private const int PersonalLoan = 3;

    // Adds the 4 seeded products and a customer (with or without a profile). Returns the customer's id.
    private static async Task<int> SetUp(AppDbContext db, bool withProfile = true)
    {
        db.Database.EnsureCreated();   // loads the seeded products into the in-memory database
        var user = new User { Email = "c@test", PasswordHash = "x", Role = UserRole.Customer };
        if (withProfile)
            user.Profile = new CustomerProfile { FullName = "Priya Sharma", Phone = "+91 98201 45672", Address = "Mumbai" };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    [Fact]
    public async Task Apply_ForLoan_IsSubmittedWithReferenceNo()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);

        var result = await service.CreateAsync(userId, new CreateApplicationRequest { ProductId = PersonalLoan, Amount = 300000 });

        Assert.Equal(ApplicationStatus.Submitted, result.Status);
        Assert.Equal("Personal Loan", result.ProductName);
        Assert.Equal($"SB-APP-{result.Id:D5}", result.ReferenceNo);
    }

    [Fact]
    public async Task Apply_ForLoanWithoutAmount_Fails()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);

        await Assert.ThrowsAsync<AppException>(() =>
            service.CreateAsync(userId, new CreateApplicationRequest { ProductId = PersonalLoan }));
    }

    [Fact]
    public async Task Apply_ForSavingsAccount_IgnoresAmount()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);

        var result = await service.CreateAsync(userId, new CreateApplicationRequest { ProductId = SavingsAccount, Amount = 5000 });

        Assert.Null(result.Amount);
    }

    [Fact]
    public async Task Apply_WithoutProfile_Fails()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db, withProfile: false);
        var service = new ApplicationService(db);

        await Assert.ThrowsAsync<AppException>(() =>
            service.CreateAsync(userId, new CreateApplicationRequest { ProductId = SavingsAccount }));
    }

    [Fact]
    public async Task Customer_CannotOpenSomeoneElsesApplication()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);
        var application = await service.CreateAsync(userId, new CreateApplicationRequest { ProductId = SavingsAccount });

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            service.GetByIdAsync(application.Id, userId: 999, isAdmin: false));

        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Reject_WithoutRemarks_Fails()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);
        var application = await service.CreateAsync(userId, new CreateApplicationRequest { ProductId = SavingsAccount });

        await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateStatusAsync(application.Id, new UpdateApplicationStatusRequest { Status = ApplicationStatus.Rejected }));
    }

    [Fact]
    public async Task Approve_ThenChangeAgain_Fails()
    {
        using var db = TestData.CreateDb();
        var userId = await SetUp(db);
        var service = new ApplicationService(db);
        var application = await service.CreateAsync(userId, new CreateApplicationRequest { ProductId = SavingsAccount });

        var approved = await service.UpdateStatusAsync(application.Id,
            new UpdateApplicationStatusRequest { Status = ApplicationStatus.Approved, Remarks = "Welcome!" });

        Assert.Equal(ApplicationStatus.Approved, approved.Status);
        Assert.Equal("Welcome!", approved.Remarks);
        await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateStatusAsync(application.Id,
                new UpdateApplicationStatusRequest { Status = ApplicationStatus.Rejected, Remarks = "Changed my mind" }));
    }
}
