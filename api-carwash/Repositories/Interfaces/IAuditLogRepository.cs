namespace CarWash.Api.Repositories.Interfaces;

public interface IAuditLogRepository
{
    Task LogAsync(string eventType, string? transactionId, string? invoiceId, string? details, string level = "Info");
}
