using BankingApp.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BankingApp.Tests;

// Shared helpers for tests.
public static class TestData
{
    // A fake key used only in tests.
    public const string JwtKey = "test-only-key-that-is-long-enough-for-hmac-sha256-signing";

    // A fresh, empty in-memory database for each test (no SQL Server needed).
    public static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static IConfiguration CreateConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = JwtKey,
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test",
                ["Jwt:ExpiryMinutes"] = "60",
                ["BlobStorage:ConnectionString"] = "UseDevelopmentStorage=true"
            })
            .Build();
}
