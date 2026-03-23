using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;

namespace CarWash.Api.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _ctx;

    public AuditLogRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task LogAsync(string eventType, string? transactionId, string? invoiceId, string? details, string level = "Info")
    {
        _ctx.AuditLogs.Add(new AuditLog
        {
            EventType = eventType,
            TransactionId = transactionId,
            InvoiceId = invoiceId,
            Details = details,
            Level = level,
            OccurredAt = DateTime.UtcNow
        });

        await _ctx.SaveChangesAsync();
    }
}
