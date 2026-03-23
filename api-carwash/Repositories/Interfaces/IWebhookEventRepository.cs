using CarWash.Api.Models;

namespace CarWash.Api.Repositories.Interfaces;

public interface IWebhookEventRepository
{
    Task AddAsync(WebhookEvent evt);
    Task UpdateAsync(WebhookEvent evt);
    Task<WebhookEvent?> GetByTransactionIdAsync(string transactionId);
    Task<WebhookEvent?> GetByIdAsync(int id);
}
