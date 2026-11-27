using System.Text;
using BankingApp.Api.Dtos;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Http;

namespace BankingApp.Tests;

public class NotificationTests
{
    private class FakeBlobService : BlobService
    {
        public FakeBlobService() : base(TestData.CreateConfig()) { }
        public override Task<string> UploadAsync(Stream content, string extension, string contentType) =>
            Task.FromResult("fake" + extension);
    }

    [Fact]
    public async Task ApplicationLifecycle_CreatesANotificationAtEachStep()
    {
        using var db = TestData.CreateDb();
        db.Database.EnsureCreated(); // seeded products
        var user = new User
        {
            Email = "c@test", PasswordHash = "x", Role = UserRole.Customer,
            Profile = new CustomerProfile { FullName = "Priya", Phone = "+91 98201 45672", Address = "Mumbai" }
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var applications = new ApplicationService(db);
        var notifications = new NotificationService(db);

        var app = await applications.CreateAsync(user.Id, new CreateApplicationRequest { ProductId = 3, Amount = 100000 });
        await applications.UpdateStatusAsync(app.Id, new UpdateApplicationStatusRequest { Status = ApplicationStatus.UnderReview });
        await applications.UpdateStatusAsync(app.Id, new UpdateApplicationStatusRequest
        {
            Status = ApplicationStatus.Rejected, Remarks = "Income proof missing"
        });

        var messages = (await notifications.GetMyAsync(user.Id)).Select(n => n.Message).ToList();
        Assert.Equal(new[]
        {
            "Your Personal Loan application was rejected: Income proof missing",   // newest first
            "Your Personal Loan application is now under review.",
            "Your Personal Loan application was submitted."
        }, messages);
    }

    [Fact]
    public async Task KycRejection_NotifiesWithReason()
    {
        using var db = TestData.CreateDb();
        var user = new User { Email = "c@test", PasswordHash = "x", Role = UserRole.Customer };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var kyc = new KycService(db, new FakeBlobService());
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.7 test");
        var doc = await kyc.UploadAsync(user.Id, DocumentType.ProofOfAddress,
            new FormFile(new MemoryStream(pdf), 0, pdf.Length, "file", "bill.pdf"));

        await kyc.UpdateStatusAsync(doc.Id, new UpdateKycStatusRequest { Status = KycStatus.Rejected, Remarks = "Older than 3 months" });

        var notification = Assert.Single(await new NotificationService(db).GetMyAsync(user.Id));
        Assert.Equal("Your Proof of Address document was rejected: Older than 3 months", notification.Message);
        Assert.False(notification.IsRead);
    }

    [Fact]
    public async Task MarkAllRead_OnlyAffectsThatCustomer()
    {
        using var db = TestData.CreateDb();
        NotificationService.Add(db, 1, "for customer 1");
        NotificationService.Add(db, 2, "for customer 2");
        await db.SaveChangesAsync();
        var service = new NotificationService(db);

        await service.MarkAllReadAsync(1);

        Assert.True((await service.GetMyAsync(1)).Single().IsRead);
        Assert.False((await service.GetMyAsync(2)).Single().IsRead);
    }
}
