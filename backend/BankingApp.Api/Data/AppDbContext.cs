using BankingApp.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BankingApp.Api.Data;

// The connection between our C# classes and the SQL Server tables.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<KycDocument> KycDocuments => Set<KycDocument>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Save every enum as text ("Approved") instead of a number (2).
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(30);

        // We always save times in UTC. This marks them as UTC again when they are read back,
        // so the API sends "...Z" and the browser shows the correct local time.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    private class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
        {
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Users: email must be unique.
        modelBuilder.Entity<User>(user =>
        {
            user.HasIndex(u => u.Email).IsUnique();
            user.Property(u => u.Email).HasMaxLength(256);
            user.Property(u => u.FullName).HasMaxLength(100);
        });

        // CustomerProfiles: one profile per user.
        modelBuilder.Entity<CustomerProfile>(profile =>
        {
            profile.HasIndex(p => p.UserId).IsUnique();
            profile.HasOne(p => p.User)
                   .WithOne(u => u.Profile)
                   .HasForeignKey<CustomerProfile>(p => p.UserId);
            profile.Property(p => p.FullName).HasMaxLength(100);
            profile.Property(p => p.Phone).HasMaxLength(20);
            profile.Property(p => p.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(product =>
        {
            product.Property(p => p.Name).HasMaxLength(100);
            product.Property(p => p.Description).HasMaxLength(500);
        });

        // Applications: money is stored with 2 decimal places.
        modelBuilder.Entity<Application>(application =>
        {
            application.Property(a => a.Amount).HasPrecision(18, 2);
            application.Property(a => a.Remarks).HasMaxLength(500);
        });

        modelBuilder.Entity<KycDocument>(document =>
        {
            document.Property(d => d.FileName).HasMaxLength(255);
            document.Property(d => d.BlobName).HasMaxLength(100);
            document.Property(d => d.Remarks).HasMaxLength(500);
        });

        modelBuilder.Entity<Notification>()
                    .Property(n => n.Message).HasMaxLength(500);

        modelBuilder.Entity<SupportTicket>()
                    .Property(t => t.Subject).HasMaxLength(200);

        // TicketMessages: deleting a user must not try to delete their messages
        // through two different paths (user → message and user → ticket → message),
        // which SQL Server does not allow. So the sender link does not cascade.
        modelBuilder.Entity<TicketMessage>(message =>
        {
            message.HasOne(m => m.SenderUser)
                   .WithMany()
                   .HasForeignKey(m => m.SenderUserId)
                   .OnDelete(DeleteBehavior.Restrict);
            message.Property(m => m.Message).HasMaxLength(4000);
        });

        SeedProducts(modelBuilder);
    }

    // The four starting products. Admins can add more later.
    private static void SeedProducts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Savings Account",
                Type = ProductType.SavingsAccount,
                Description = "Everyday account with 3.5% interest p.a., free debit card and no minimum balance for the first year."
            },
            new Product
            {
                Id = 2,
                Name = "Credit Card",
                Type = ProductType.CreditCard,
                Description = "Lifetime-free card with up to ₹3,00,000 limit, 1% cashback on all spends and 45 days interest-free credit."
            },
            new Product
            {
                Id = 3,
                Name = "Personal Loan",
                Type = ProductType.PersonalLoan,
                Description = "Unsecured loan from ₹50,000 to ₹10,00,000 for up to 5 years, starting at 10.5% p.a."
            },
            new Product
            {
                Id = 4,
                Name = "Fixed Deposit",
                Type = ProductType.FixedDeposit,
                Description = "Lock in up to 7.1% p.a. for 1 to 5 years. Minimum deposit ₹10,000."
            });
    }
}
