using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Models;

namespace CarWash.Api.Repositories.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task<Transaction?> GetByIdAsync(int id);
    Task<Transaction?> GetByAwoaraIdAsync(string awoaraTransactionId);
    Task<(List<Transaction> Items, int Total)> GetPagedAsync(TransactionFilterDto filter);
}
