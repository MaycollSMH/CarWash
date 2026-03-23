using CarWash.Api.Common.Dtos.Invoices;

namespace CarWash.Api.Services.Interfaces;

public interface IYaloCobroClient
{
    Task<YaloCobroInvoiceResponseDto> CreateInvoiceAsync(CreateYaloCobroInvoiceDto dto);
}
