using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ApplicationDbContext _ctx;

    public InvoiceRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(Invoice invoice)
    {
        _ctx.Invoices.Add(invoice);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        _ctx.Invoices.Update(invoice);
        await _ctx.SaveChangesAsync();
    }

    public Task<Invoice?> GetByIdAsync(int id) =>
        _ctx.Invoices
            .Include(i => i.Transactions)
            .Include(i => i.RetryLogs)
            .FirstOrDefaultAsync(i => i.Id == id);

    public Task<Invoice?> GetByOrderNumberAsync(string orderNumber) =>
        _ctx.Invoices
            .FirstOrDefaultAsync(i => i.OrderNumber == orderNumber);

    public async Task<(List<Invoice> Items, int Total)> GetPagedAsync(int page, int pageSize)
    {
        var query = _ctx.Invoices.AsQueryable();
        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task AddRetryLogAsync(RetryLog log)
    {
        _ctx.RetryLogs.Add(log);
        await _ctx.SaveChangesAsync();
    }
}
