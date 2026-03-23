using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Repositories;

public class WebhookEventRepository : IWebhookEventRepository
{
    private readonly ApplicationDbContext _ctx;

    public WebhookEventRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(WebhookEvent evt)
    {
        _ctx.WebhookEvents.Add(evt);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(WebhookEvent evt)
    {
        _ctx.WebhookEvents.Update(evt);
        await _ctx.SaveChangesAsync();
    }

    public Task<WebhookEvent?> GetByTransactionIdAsync(string transactionId) =>
        _ctx.WebhookEvents
            .FirstOrDefaultAsync(e => e.TransactionId == transactionId);

    public Task<WebhookEvent?> GetByIdAsync(int id) =>
        _ctx.WebhookEvents.FindAsync(id).AsTask();
}
