using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// KYC documents: customers upload them, admins view and verify or reject them.
public class KycService
{
    public const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    // Allowed file types, with the first bytes every real file of that type starts with.
    // Checking these bytes stops someone renaming e.g. a .exe to .pdf.
    private static readonly Dictionary<string, (string ContentType, byte[] Signature)> AllowedTypes = new()
    {
        [".pdf"] = ("application/pdf", "%PDF"u8.ToArray()),
        [".png"] = ("image/png", new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
        [".jpg"] = ("image/jpeg", new byte[] { 0xFF, 0xD8, 0xFF }),
        [".jpeg"] = ("image/jpeg", new byte[] { 0xFF, 0xD8, 0xFF }),
    };

    private readonly AppDbContext _db;
    private readonly BlobService _blobService;

    public KycService(AppDbContext db, BlobService blobService)
    {
        _db = db;
        _blobService = blobService;
    }

    public async Task<KycDocumentResponse> UploadAsync(int userId, DocumentType documentType, IFormFile file)
    {
        if (file.Length == 0)
            throw new AppException("The file is empty.");
        if (file.Length > MaxFileSize)
            throw new AppException("The file is larger than 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedTypes.TryGetValue(extension, out var type))
            throw new AppException("Only PDF, JPG or PNG files are allowed.");

        await using var stream = file.OpenReadStream();
        if (!await StartsWithAsync(stream, type.Signature))
            throw new AppException("The file content doesn't match its type. Please upload a real PDF, JPG or PNG.");

        stream.Position = 0;
        var blobName = await _blobService.UploadAsync(stream, extension, type.ContentType);

        var document = new KycDocument
        {
            UserId = userId,
            DocumentType = documentType,
            FileName = Path.GetFileName(file.FileName),
            BlobName = blobName,
            Status = KycStatus.Pending
        };
        _db.KycDocuments.Add(document);
        await _db.SaveChangesAsync();

        return (await GetForUserAsync(userId)).First(d => d.Id == document.Id);
    }

    // The customer's own documents (also shown on the admin's application detail page).
    public async Task<List<KycDocumentResponse>> GetForUserAsync(int userId)
    {
        var documents = await BaseQuery()
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
        return documents.Select(ToResponse).ToList();
    }

    // Admin: every document, optionally only one status.
    public async Task<List<KycDocumentResponse>> GetAllAsync(KycStatus? status)
    {
        var query = BaseQuery();
        if (status != null)
            query = query.Where(d => d.Status == status);

        var documents = await query.OrderByDescending(d => d.CreatedAt).ToListAsync();
        return documents.Select(ToResponse).ToList();
    }

    // A 5-minute link to open the file. Customers can only open their own documents.
    public async Task<ViewUrlResponse> GetViewUrlAsync(int id, int userId, bool isAdmin)
    {
        var document = await _db.KycDocuments.FindAsync(id);
        if (document == null || (!isAdmin && document.UserId != userId))
            throw new AppException("Document not found.", StatusCodes.Status404NotFound);

        return new ViewUrlResponse { Url = _blobService.GetReadUrl(document.BlobName) };
    }

    // Admin: verify or reject a pending document.
    public async Task<KycDocumentResponse> UpdateStatusAsync(int id, UpdateKycStatusRequest request)
    {
        var document = await BaseQuery().FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new AppException("Document not found.", StatusCodes.Status404NotFound);

        if (request.Status == KycStatus.Pending)
            throw new AppException("A document can only be verified or rejected.");
        if (document.Status != KycStatus.Pending)
            throw new AppException($"This document has already been {document.Status.ToString().ToLower()}.");
        if (request.Status == KycStatus.Rejected && string.IsNullOrWhiteSpace(request.Remarks))
            throw new AppException("Please give a reason for rejecting the document.");

        document.Status = request.Status;
        document.Remarks = request.Remarks?.Trim();

        // Tell the customer, e.g. "Your Passport document was verified."
        var name = DocumentLabel(document.DocumentType);
        NotificationService.Add(_db, document.UserId, request.Status == KycStatus.Verified
            ? $"Your {name} document was verified."
            : $"Your {name} document was rejected: {document.Remarks}");

        await _db.SaveChangesAsync();

        return ToResponse(document);
    }

    // "ProofOfAddress" → "Proof of Address", for messages to the customer.
    private static string DocumentLabel(DocumentType type) => type switch
    {
        DocumentType.NationalId => "National ID",
        DocumentType.DrivingLicence => "Driving Licence",
        DocumentType.ProofOfAddress => "Proof of Address",
        DocumentType.IncomeProof => "Income Proof",
        _ => type.ToString()
    };

    private IQueryable<KycDocument> BaseQuery() =>
        _db.KycDocuments.Include(d => d.User).ThenInclude(u => u!.Profile);

    private static async Task<bool> StartsWithAsync(Stream stream, byte[] signature)
    {
        var buffer = new byte[signature.Length];
        var read = await stream.ReadAsync(buffer);
        return read == signature.Length && buffer.SequenceEqual(signature);
    }

    // Also used by ApplicationService for the admin's application detail page.
    public static KycDocumentResponse ToResponse(KycDocument d) => new()
    {
        Id = d.Id,
        DocumentType = d.DocumentType,
        FileName = d.FileName,
        Status = d.Status,
        Remarks = d.Remarks,
        CreatedAt = d.CreatedAt,
        CustomerEmail = d.User!.Email,
        CustomerName = d.User.Profile?.FullName
    };
}
