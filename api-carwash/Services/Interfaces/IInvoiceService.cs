using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Shared;

namespace CarWash.Api.Services.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceDto?> GetByIdAsync(int id);
    Task<PagedResultDto<InvoiceDto>> GetAllAsync(int page, int pageSize);
    Task<bool> RetryAsync(int invoiceId);
}
