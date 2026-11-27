using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BankingApp.Api.Services;

// Registration, login and creating the JWT token.
public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // Public sign-up. Always creates a Customer — the role is never taken from the request.
    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);

        if (await _db.Users.AnyAsync(u => u.Email == email))
            throw new AppException("An account with this email already exists.", StatusCodes.Status409Conflict);

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Customer
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreateLoginResponse(user, fullName: null);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var user = await _db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Email == email);

        // Same message for "no such email" and "wrong password", so attackers
        // can't find out which emails are registered.
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new AppException("Invalid email or password.", StatusCodes.Status401Unauthorized);

        if (!user.IsActive)
            throw new AppException("Your account has been deactivated. Please contact the bank.", StatusCodes.Status403Forbidden);

        // Customers keep their name in the profile; staff have it on the user.
        var fullName = user.Role == UserRole.Customer ? user.Profile?.FullName : user.FullName;
        return CreateLoginResponse(user, fullName);
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private LoginResponse CreateLoginResponse(User user, string? fullName)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue("Jwt:ExpiryMinutes", 60));

        return new LoginResponse
        {
            Token = CreateToken(user, expiresAt),
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email,
            Role = user.Role,
            FullName = fullName
        };
    }

    // The token says who the user is (id, email, role). It is signed with our secret key,
    // so the API can trust it on every request without looking the user up again.
    private string CreateToken(User user, DateTime expiresAt)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
