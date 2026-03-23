using CarWash.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<WashProgram> WashPrograms => Set<WashProgram>();
    public DbSet<RetryLog> RetryLogs => Set<RetryLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Transaction -> Invoice (optional FK)
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Invoice)
            .WithMany(i => i.Transactions)
            .HasForeignKey(t => t.InvoiceId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // Transaction -> WebhookEvent
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.WebhookEvent)
            .WithMany()
            .HasForeignKey(t => t.WebhookEventId)
            .OnDelete(DeleteBehavior.Restrict);

        // RetryLog -> Invoice
        modelBuilder.Entity<RetryLog>()
            .HasOne(r => r.Invoice)
            .WithMany(i => i.RetryLogs)
            .HasForeignKey(r => r.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Decimal precision
        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>()
            .Property(t => t.TaxAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>()
            .Property(t => t.TotalAmount).HasPrecision(18, 2);

        modelBuilder.Entity<Invoice>()
            .Property(i => i.Subtotal).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>()
            .Property(i => i.TaxAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Invoice>()
            .Property(i => i.Total).HasPrecision(18, 2);

        modelBuilder.Entity<WashProgram>()
            .Property(w => w.Price).HasPrecision(18, 2);

        // Indexes
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => t.AwoaraTransactionId).IsUnique();
        modelBuilder.Entity<Invoice>()
            .HasIndex(i => i.OrderNumber).IsUnique();
        modelBuilder.Entity<WebhookEvent>()
            .HasIndex(e => e.TransactionId);
    }
}
