using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using BankingApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Api.Controllers;

[ApiController]
[Route("api/kyc")]
public class KycController : ControllerBase
{
    private readonly KycService _kycService;

    public KycController(KycService kycService)
    {
        _kycService = kycService;
    }

    // POST /api/kyc/upload — form fields: documentType, file.
    [HttpPost("upload")]
    [Authorize(Roles = "Customer")]
    [RequestSizeLimit(6 * 1024 * 1024)] // a little above 5 MB to leave room for the form fields
    public async Task<ActionResult<KycDocumentResponse>> Upload([FromForm] UploadKycRequest request)
    {
        return Ok(await _kycService.UploadAsync(User.GetUserId(), request.DocumentType, request.File));
    }

    // GET /api/kyc/my — the customer's own documents.
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<KycDocumentResponse>>> GetMy()
    {
        return Ok(await _kycService.GetForUserAsync(User.GetUserId()));
    }

    // GET /api/kyc?status=Pending — admin: all documents.
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<KycDocumentResponse>>> GetAll([FromQuery] KycStatus? status)
    {
        return Ok(await _kycService.GetAllAsync(status));
    }

    // GET /api/kyc/5/view — a 5-minute link to open the file.
    [HttpGet("{id:int}/view")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<ActionResult<ViewUrlResponse>> GetViewUrl(int id)
    {
        return Ok(await _kycService.GetViewUrlAsync(id, User.GetUserId(), User.IsInRole("Admin")));
    }

    // PUT /api/kyc/5/status — admin: Verified or Rejected.
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<KycDocumentResponse>> UpdateStatus(int id, UpdateKycStatusRequest request)
    {
        return Ok(await _kycService.UpdateStatusAsync(id, request));
    }
}
