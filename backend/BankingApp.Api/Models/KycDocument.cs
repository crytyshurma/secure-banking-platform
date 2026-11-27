namespace BankingApp.Api.Models;

// Information about an uploaded KYC file. The file itself is stored in Azure Blob Storage.
public class KycDocument
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DocumentType DocumentType { get; set; }

    // Name the customer uploaded (e.g. passport_priya.pdf), shown in the UI.
    public string FileName { get; set; } = string.Empty;

    // Name of the file inside Blob Storage (a random GUID, never the original name).
    public string BlobName { get; set; } = string.Empty;

    public KycStatus Status { get; set; } = KycStatus.Pending;

    // Reason for rejection, shown to the customer.
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
