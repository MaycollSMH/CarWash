using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repo;

    public TransactionService(ITransactionRepository repo) => _repo = repo;

    public async Task<PagedResultDto<TransactionDto>> GetAllAsync(TransactionFilterDto filter)
    {
        var (items, total) = await _repo.GetPagedAsync(filter);

        return new PagedResultDto<TransactionDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TransactionDto?> GetByIdAsync(int id)
    {
        var t = await _repo.GetByIdAsync(id);
        return t == null ? null : MapToDto(t);
    }

    public async Task<TransactionDto?> GetByAwoaraIdAsync(string awoaraTransactionId)
    {
        var t = await _repo.GetByAwoaraIdAsync(awoaraTransactionId);
        return t == null ? null : MapToDto(t);
    }

    private static TransactionDto MapToDto(Models.Transaction t) => new()
    {
        Id = t.Id,
        AwoaraTransactionId = t.AwoaraTransactionId,
        MachineId = t.MachineId,
        WashProgramId = t.WashProgramId,
        WashProgramName = t.WashProgramName,
        Amount = t.Amount,
        TaxAmount = t.TaxAmount,
        TotalAmount = t.TotalAmount,
        Currency = t.Currency,
        Status = t.Status,
        CustomerName = t.CustomerName,
        DeliveryChannel = t.DeliveryChannel,
        TransactionDate = t.TransactionDate,
        CreatedAt = t.CreatedAt,
        Invoice = t.Invoice == null ? null : new InvoiceSummaryDto
        {
            Id = t.Invoice.Id,
            YaloCobroInvoiceId = t.Invoice.YaloCobroInvoiceId,
            Status = t.Invoice.Status,
            GeneratedAt = t.Invoice.GeneratedAt
        }
    };
}
