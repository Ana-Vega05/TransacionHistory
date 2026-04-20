using TransactionHistory.Domain.Entities;
using TransactionHistory.Domain.Models;

namespace TransactionHistory.Application.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction>        CreateAsync(Transaction transaction);
    Task<Transaction?>       GetByIdAsync(string transactionId);
    Task<List<Transaction>>  GetAllAsync();
    Task<Transaction?>       UpdateAsync(string transactionId, UpdateTransactionDto dto);
    Task<bool>               DeleteAsync(string transactionId);
}