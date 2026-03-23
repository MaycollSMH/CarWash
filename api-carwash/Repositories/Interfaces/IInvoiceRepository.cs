using CarWash.Api.Models;

namespace CarWash.Api.Repositories.Interfaces;

public interface IInvoiceRepository
{
    Task AddAsync(Invoice invoice);
    Task UpdateAsync(Invoice invoice);
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice?> GetByOrderNumberAsync(string orderNumber);
    Task<(List<Invoice> Items, int Total)> GetPagedAsync(int page, int pageSize);
    Task AddRetryLogAsync(RetryLog log);
}
