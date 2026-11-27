using BankingApp.Api.Data;
using BankingApp.Api.Dtos;
using BankingApp.Api.Helpers;
using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.Api.Services;

// Products, applying for a product, and the admin's review of applications.
public class ApplicationService
{
    private readonly AppDbContext _db;

    public ApplicationService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductResponse>> GetProductsAsync()
    {
        return await _db.Products
            .OrderBy(p => p.Id)
            .Select(p => new ProductResponse { Id = p.Id, Name = p.Name, Type = p.Type, Description = p.Description })
            .ToListAsync();
    }

    // A customer applies for a product.
    public async Task<ApplicationResponse> CreateAsync(int userId, CreateApplicationRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId)
            ?? throw new AppException("Product not found.", StatusCodes.Status404NotFound);

        if (!await _db.CustomerProfiles.AnyAsync(p => p.UserId == userId))
            throw new AppException("Please complete your profile before applying.");

        // A savings account has no amount; every other product needs one.
        decimal? amount = null;
        if (product.Type != ProductType.SavingsAccount)
        {
            if (request.Amount is null or <= 0)
                throw new AppException("Please enter an amount greater than zero.");
            amount = request.Amount;
        }

        var application = new Application
        {
            UserId = userId,
            ProductId = product.Id,
            Amount = amount,
            Status = ApplicationStatus.Submitted
        };

        _db.Applications.Add(application);
        NotificationService.Add(_db, userId, $"Your {product.Name} application was submitted.");
        await _db.SaveChangesAsync();

        return await GetByIdAsync(application.Id, userId, isAdmin: false);
    }

    // "My Applications": only the logged-in customer's applications.
    public async Task<List<ApplicationResponse>> GetMyAsync(int userId)
    {
        var applications = await BaseQuery()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
        return applications.Select(ToResponse).ToList();
    }

    // Admin: every application, optionally only one status.
    public async Task<List<ApplicationResponse>> GetAllAsync(ApplicationStatus? status)
    {
        var query = BaseQuery();
        if (status != null)
            query = query.Where(a => a.Status == status);

        var applications = await query
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
        return applications.Select(ToResponse).ToList();
    }

    // One application with the customer's details. Customers can only open their own.
    public async Task<ApplicationDetailResponse> GetByIdAsync(int id, int userId, bool isAdmin)
    {
        var application = await BaseQuery().FirstOrDefaultAsync(a => a.Id == id);

        // "Not found" (not "forbidden") for someone else's application, so ids can't be probed.
        if (application == null || (!isAdmin && application.UserId != userId))
            throw new AppException("Application not found.", StatusCodes.Status404NotFound);

        var profile = application.User!.Profile;
        var detail = new ApplicationDetailResponse
        {
            CustomerPhone = profile?.Phone,
            CustomerDateOfBirth = profile?.DateOfBirth,
            CustomerAddress = profile?.Address
        };
        CopyResponse(application, detail);

        if (isAdmin)
        {
            var documents = await _db.KycDocuments
                .Include(d => d.User).ThenInclude(u => u!.Profile)
                .Where(d => d.UserId == application.UserId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
            detail.KycDocuments = documents.Select(KycService.ToResponse).ToList();
        }
        return detail;
    }

    // Admin: move an application to Under Review, Approved or Rejected.
    public async Task<ApplicationDetailResponse> UpdateStatusAsync(int id, UpdateApplicationStatusRequest request)
    {
        var application = await _db.Applications.Include(a => a.Product).FirstOrDefaultAsync(a => a.Id == id)
            ?? throw new AppException("Application not found.", StatusCodes.Status404NotFound);

        if (request.Status == ApplicationStatus.Submitted)
            throw new AppException("An application can't be moved back to Submitted.");

        // Approved and Rejected are final decisions.
        if (application.Status is ApplicationStatus.Approved or ApplicationStatus.Rejected)
            throw new AppException($"This application has already been {application.Status.ToString().ToLower()}.");

        if (request.Status == ApplicationStatus.Rejected && string.IsNullOrWhiteSpace(request.Remarks))
            throw new AppException("Please add remarks explaining why the application is rejected.");

        application.Status = request.Status;
        application.Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? application.Remarks : request.Remarks.Trim();
        application.UpdatedAt = DateTime.UtcNow;

        // Tell the customer, e.g. "Your Personal Loan application was approved."
        var product = application.Product!.Name;
        var message = request.Status switch
        {
            ApplicationStatus.UnderReview => $"Your {product} application is now under review.",
            ApplicationStatus.Approved => $"Your {product} application was approved.",
            _ => $"Your {product} application was rejected: {application.Remarks}"
        };
        NotificationService.Add(_db, application.UserId, message);

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id, application.UserId, isAdmin: true);
    }

    // Loads the product and the customer (with profile) together with each application.
    private IQueryable<Application> BaseQuery() =>
        _db.Applications
            .Include(a => a.Product)
            .Include(a => a.User).ThenInclude(u => u!.Profile);

    public static string ReferenceNo(int id) => $"SB-APP-{id:D5}";

    private static ApplicationResponse ToResponse(Application a)
    {
        var response = new ApplicationResponse();
        CopyResponse(a, response);
        return response;
    }

    private static void CopyResponse(Application a, ApplicationResponse target)
    {
        target.Id = a.Id;
        target.ReferenceNo = ReferenceNo(a.Id);
        target.ProductName = a.Product!.Name;
        target.ProductType = a.Product.Type;
        target.Amount = a.Amount;
        target.Status = a.Status;
        target.Remarks = a.Remarks;
        target.CreatedAt = a.CreatedAt;
        target.UpdatedAt = a.UpdatedAt;
        target.CustomerEmail = a.User!.Email;
        target.CustomerName = a.User.Profile?.FullName;
    }
}
