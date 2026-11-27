using System.Security.Claims;

namespace BankingApp.Api.Helpers;

public static class ClaimsPrincipalExtensions
{
    // Reads the logged-in user's id from their JWT token.
    // Always use this instead of trusting an id sent in the request.
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
