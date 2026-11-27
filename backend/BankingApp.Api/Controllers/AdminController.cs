using BankingApp.Api.Dtos;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

// Agent accounts. Only admins can call these endpoints.
[ApiController]
[Route("api/admin/agents")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService)
    {
        _adminService = adminService;
    }

    // GET /api/admin/agents
    [HttpGet]
    public async Task<ActionResult<List<AgentResponse>>> GetAgents()
    {
        return Ok(await _adminService.GetAgentsAsync());
    }

    // POST /api/admin/agents
    [HttpPost]
    public async Task<ActionResult<AgentResponse>> CreateAgent(CreateAgentRequest request)
    {
        return Ok(await _adminService.CreateAgentAsync(request));
    }
}
