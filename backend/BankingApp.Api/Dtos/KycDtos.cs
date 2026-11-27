using System.ComponentModel.DataAnnotations;
using BankingApp.Api.Models;

namespace BankingApp.Api.Dtos;

// Sent as a form with a file (multipart/form-data), not as JSON.
public class UploadKycRequest
{
    [Required]
    public DocumentType DocumentType { get; set; }

    [Required]
    public IFormFile File { get; set; } = null!;
}

public class KycDocumentResponse
{
    public int Id { get; set; }
    public DocumentType DocumentType { get; set; }
    public string FileName { get; set; } = string.Empty;
    public KycStatus Status { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
}

public class UpdateKycStatusRequest
{
    // Verified or Rejected.
    [Required]
    public KycStatus Status { get; set; }

    // Shown to the customer. Required when rejecting.
    [MaxLength(500)]
    public string? Remarks { get; set; }
}

public class ViewUrlResponse
{
    public string Url { get; set; } = string.Empty;
}
