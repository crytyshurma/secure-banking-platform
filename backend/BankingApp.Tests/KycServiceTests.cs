using System.Text;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Http;

namespace BankingApp.Tests;

public class KycServiceTests
{
    // Pretends to be Blob Storage: remembers nothing, never calls Azure.
    private class FakeBlobService : BlobService
    {
        public FakeBlobService() : base(TestData.CreateConfig()) { }
        public int Uploads { get; private set; }

        public override Task<string> UploadAsync(Stream content, string extension, string contentType)
        {
            Uploads++;
            return Task.FromResult($"fake{extension}");
        }

        public override string GetReadUrl(string blobName) => $"https://fake/{blobName}";
    }

    private static IFormFile MakeFile(string fileName, byte[] content) =>
        new FormFile(new MemoryStream(content), 0, content.Length, "file", fileName);

    private static readonly byte[] RealPdf = Encoding.ASCII.GetBytes("%PDF-1.7 fake pdf content");

    private static async Task<(KycService Service, FakeBlobService Blob, int UserId)> SetUp()
    {
        var db = TestData.CreateDb();
        var user = new User { Email = "c@test", PasswordHash = "x", Role = UserRole.Customer };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var blob = new FakeBlobService();
        return (new KycService(db, blob), blob, user.Id);
    }

    [Fact]
    public async Task Upload_Pdf_IsSavedAsPending()
    {
        var (service, blob, userId) = await SetUp();

        var result = await service.UploadAsync(userId, DocumentType.Passport, MakeFile("passport.pdf", RealPdf));

        Assert.Equal(KycStatus.Pending, result.Status);
        Assert.Equal("passport.pdf", result.FileName);
        Assert.Equal(1, blob.Uploads);
    }

    [Fact]
    public async Task Upload_WrongExtension_Fails()
    {
        var (service, blob, userId) = await SetUp();

        await Assert.ThrowsAsync<AppException>(() =>
            service.UploadAsync(userId, DocumentType.Passport, MakeFile("virus.exe", RealPdf)));
        Assert.Equal(0, blob.Uploads);
    }

    [Fact]
    public async Task Upload_RenamedFile_Fails()
    {
        var (service, blob, userId) = await SetUp();
        var notReallyAPdf = Encoding.ASCII.GetBytes("MZ this is actually a program");

        await Assert.ThrowsAsync<AppException>(() =>
            service.UploadAsync(userId, DocumentType.Passport, MakeFile("passport.pdf", notReallyAPdf)));
        Assert.Equal(0, blob.Uploads);
    }

    [Fact]
    public async Task Upload_TooLarge_Fails()
    {
        var (service, _, userId) = await SetUp();
        var big = new byte[KycService.MaxFileSize + 1];
        RealPdf.CopyTo(big, 0);

        await Assert.ThrowsAsync<AppException>(() =>
            service.UploadAsync(userId, DocumentType.Passport, MakeFile("big.pdf", big)));
    }

    [Fact]
    public async Task Customer_CannotViewSomeoneElsesDocument()
    {
        var (service, _, userId) = await SetUp();
        var doc = await service.UploadAsync(userId, DocumentType.Passport, MakeFile("passport.pdf", RealPdf));

        var ex = await Assert.ThrowsAsync<AppException>(() => service.GetViewUrlAsync(doc.Id, userId: 999, isAdmin: false));

        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Reject_WithoutReason_Fails_AndVerifyIsFinal()
    {
        var (service, _, userId) = await SetUp();
        var doc = await service.UploadAsync(userId, DocumentType.Passport, MakeFile("passport.pdf", RealPdf));

        await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateStatusAsync(doc.Id, new UpdateKycStatusRequest { Status = KycStatus.Rejected }));

        var verified = await service.UpdateStatusAsync(doc.Id, new UpdateKycStatusRequest { Status = KycStatus.Verified });
        Assert.Equal(KycStatus.Verified, verified.Status);

        await Assert.ThrowsAsync<AppException>(() =>
            service.UpdateStatusAsync(doc.Id, new UpdateKycStatusRequest { Status = KycStatus.Rejected, Remarks = "x" }));
    }
}
