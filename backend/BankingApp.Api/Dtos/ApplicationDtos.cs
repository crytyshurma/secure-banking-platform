using System.ComponentModel.DataAnnotations;
using BankingApp.Api.Models;

namespace BankingApp.Api.Dtos;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class CreateApplicationRequest
{
    [Required]
    public int ProductId { get; set; }

    // Loan amount, card limit or deposit amount. Leave empty for a savings account.
    public decimal? Amount { get; set; }
}

// One row in "My Applications" or the admin's Applications list.
public class ApplicationResponse
{
    public int Id { get; set; }
    public string ReferenceNo { get; set; } = string.Empty;   // e.g. SB-APP-00012
    public string ProductName { get; set; } = string.Empty;
    public ProductType ProductType { get; set; }
    public decimal? Amount { get; set; }
    public ApplicationStatus Status { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
}

// The admin's application detail page: the application plus the customer's details.
public class ApplicationDetailResponse : ApplicationResponse
{
    public string? CustomerPhone { get; set; }
    public DateOnly? CustomerDateOfBirth { get; set; }
    public string? CustomerAddress { get; set; }

    // The customer's KYC documents, so the admin can check them before deciding.
    public List<KycDocumentResponse> KycDocuments { get; set; } = new();
}

public class UpdateApplicationStatusRequest
{
    // UnderReview, Approved or Rejected.
    [Required]
    public ApplicationStatus Status { get; set; }

    // Shown to the customer. Required when rejecting.
    [MaxLength(500)]
    public string? Remarks { get; set; }
}
