using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationService _applicationService;

    public ApplicationsController(ApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    // POST /api/applications — customer applies for a product.
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<ApplicationResponse>> Create(CreateApplicationRequest request)
    {
        return Ok(await _applicationService.CreateAsync(User.GetUserId(), request));
    }

    // GET /api/applications/my — the customer's own applications.
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<ApplicationResponse>>> GetMy()
    {
        return Ok(await _applicationService.GetMyAsync(User.GetUserId()));
    }

    // GET /api/applications?status=UnderReview — admin: all applications.
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ApplicationResponse>>> GetAll([FromQuery] ApplicationStatus? status)
    {
        return Ok(await _applicationService.GetAllAsync(status));
    }

    // GET /api/applications/5 — customer (own only) or admin.
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<ApplicationDetailResponse>> GetById(int id)
    {
        return Ok(await _applicationService.GetByIdAsync(id, User.GetUserId(), User.IsInRole("Admin")));
    }

    // PUT /api/applications/5/status — admin: Under Review / Approved / Rejected.
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApplicationDetailResponse>> UpdateStatus(int id, UpdateApplicationStatusRequest request)
    {
        return Ok(await _applicationService.UpdateStatusAsync(id, request));
    }
}
