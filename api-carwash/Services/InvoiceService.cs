using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(IInvoiceRepository repo, ILogger<InvoiceService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<InvoiceDto?> GetByIdAsync(int id)
    {
        var inv = await _repo.GetByIdAsync(id);
        return inv == null ? null : MapToDto(inv);
    }

    public async Task<PagedResultDto<InvoiceDto>> GetAllAsync(int page, int pageSize)
    {
        var (items, total) = await _repo.GetPagedAsync(page, pageSize);

        return new PagedResultDto<InvoiceDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<bool> RetryAsync(int invoiceId)
    {
        var invoice = await _repo.GetByIdAsync(invoiceId);

        if (invoice == null)
        {
            _logger.LogWarning("Retry requested for non-existent invoice {InvoiceId}", invoiceId);
            return false;
        }

        if (invoice.Status != "Failed")
        {
            _logger.LogWarning(
                "Retry requested for invoice {InvoiceId} with status {Status}. Only 'Failed' invoices can be retried.",
                invoiceId, invoice.Status);
            return false;
        }

        // Reset invoice status to pending so it can be re-processed
        invoice.Status = "Pending";
        invoice.ErrorMessage = null;
        await _repo.UpdateAsync(invoice);

        _logger.LogInformation("Invoice {InvoiceId} reset to Pending for retry", invoiceId);
        return true;
    }

    private static InvoiceDto MapToDto(Models.Invoice i) => new()
    {
        Id = i.Id,
        YaloCobroInvoiceId = i.YaloCobroInvoiceId,
        OrderNumber = i.OrderNumber,
        AwoaraTransactionId = i.AwoaraTransactionId,
        CustomerName = i.CustomerName,
        CustomerEmail = i.CustomerEmail,
        Subtotal = i.Subtotal,
        TaxAmount = i.TaxAmount,
        Total = i.Total,
        Currency = i.Currency,
        Status = i.Status,
        DeliveryChannel = i.DeliveryChannel,
        RetryCount = i.RetryCount,
        CreatedAt = i.CreatedAt,
        GeneratedAt = i.GeneratedAt,
        SentAt = i.SentAt
    };
}
