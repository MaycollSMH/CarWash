using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _ctx;

    public TransactionRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task AddAsync(Transaction transaction)
    {
        _ctx.Transactions.Add(transaction);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        _ctx.Transactions.Update(transaction);
        await _ctx.SaveChangesAsync();
    }

    public Task<Transaction?> GetByIdAsync(int id) =>
        _ctx.Transactions
            .Include(t => t.Invoice)
            .FirstOrDefaultAsync(t => t.Id == id);

    public Task<Transaction?> GetByAwoaraIdAsync(string awoaraTransactionId) =>
        _ctx.Transactions
            .Include(t => t.Invoice)
            .FirstOrDefaultAsync(t => t.AwoaraTransactionId == awoaraTransactionId);

    public async Task<(List<Transaction> Items, int Total)> GetPagedAsync(TransactionFilterDto filter)
    {
        var query = _ctx.Transactions
            .Include(t => t.Invoice)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(t => t.Status == filter.Status);

        if (!string.IsNullOrEmpty(filter.MachineId))
            query = query.Where(t => t.MachineId == filter.MachineId);

        if (filter.From.HasValue)
            query = query.Where(t => t.TransactionDate >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(t => t.TransactionDate <= filter.To.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, total);
    }
}
