namespace BankingApp.Api.Models;

// All enums are stored in the database as text (e.g. "Approved"), not numbers,
// so the tables are easy to read. See AppDbContext.ConfigureConventions.

public enum UserRole
{
    Customer,
    Agent,
    Admin
}

public enum ProductType
{
    SavingsAccount,
    CreditCard,
    PersonalLoan,
    FixedDeposit
}

public enum ApplicationStatus
{
    Submitted,
    UnderReview,
    Approved,
    Rejected
}

public enum DocumentType
{
    Passport,
    NationalId,
    DrivingLicence,
    ProofOfAddress,
    IncomeProof
}

public enum KycStatus
{
    Pending,
    Verified,
    Rejected
}

public enum TicketStatus
{
    Open,
    Closed
}
