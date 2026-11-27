using BankingApp.Api.Dtos;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

// User management. Only admins can call these endpoints.
[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService)
    {
        _adminService = adminService;
    }

    // GET /api/admin/users?role=Agent
    [HttpGet("users")]
    public async Task<ActionResult<List<UserResponse>>> GetUsers([FromQuery] UserRole? role)
    {
        return Ok(await _adminService.GetUsersAsync(role));
    }

    // POST /api/admin/agents
    [HttpPost("agents")]
    public async Task<ActionResult<UserResponse>> CreateAgent(CreateAgentRequest request)
    {
        return Ok(await _adminService.CreateAgentAsync(request));
    }

    // PUT /api/admin/users/5/active   body: { "isActive": false }
    [HttpPut("users/{id:int}/active")]
    public async Task<ActionResult<UserResponse>> SetActive(int id, SetActiveRequest request)
    {
        return Ok(await _adminService.SetActiveAsync(id, request.IsActive));
    }
}
