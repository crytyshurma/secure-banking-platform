using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Data;

// Creates the first Admin account when the app starts, if there isn't one yet.
// The email and password come from configuration (user-secrets locally,
// App Service settings on Azure) — never from the code.
public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var email = config["AdminSeed:Email"];
        var password = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("AdminSeed:Email / AdminSeed:Password not set, so no admin account was created.");
            return;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin))
            return;

        db.Users.Add(new User
        {
            Email = email.Trim().ToLowerInvariant(),
            FullName = "Administrator",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Admin
        });
        await db.SaveChangesAsync();

        logger.LogInformation("Created the first admin account ({Email}).", email);
    }
}
