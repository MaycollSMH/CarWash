using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Common.Dtos.Transactions;

namespace CarWash.Api.Services.Interfaces;

public interface ITransactionService
{
    Task<PagedResultDto<TransactionDto>> GetAllAsync(TransactionFilterDto filter);
    Task<TransactionDto?> GetByIdAsync(int id);
    Task<TransactionDto?> GetByAwoaraIdAsync(string awoaraTransactionId);
}
