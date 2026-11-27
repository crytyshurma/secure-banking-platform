using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

// The logged-in customer's own profile. The user id always comes from the token.
[ApiController]
[Route("api/profile")]
[Authorize(Roles = "Customer")]
public class ProfileController : ControllerBase
{
    private readonly ProfileService _profileService;

    public ProfileController(ProfileService profileService)
    {
        _profileService = profileService;
    }

    // GET /api/profile
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get()
    {
        return Ok(await _profileService.GetAsync(User.GetUserId()));
    }

    // POST /api/profile — create or update.
    [HttpPost]
    public async Task<ActionResult<ProfileResponse>> Save(SaveProfileRequest request)
    {
        return Ok(await _profileService.SaveAsync(User.GetUserId(), request));
    }
}
