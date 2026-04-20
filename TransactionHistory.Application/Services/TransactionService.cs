using TransactionHistory.Application.Interfaces;
using TransactionHistory.Domain.Entities;
using TransactionHistory.Domain.Models;

namespace TransactionHistory.Application.Services;

public class TransactionService
{
    private readonly ITransactionRepository _repository;

    public TransactionService(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Transaction> CreateAsync(CreateTransactionDto dto)
    {
        var transaction = new Transaction
        {
            TransactionId = Guid.NewGuid().ToString(),
            AccountId     = dto.AccountId,
            Amount        = dto.Amount,
            Type          = dto.Type,
            CreateAt      = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        };

        return await _repository.CreateAsync(transaction);
    }

    public async Task<Transaction?> GetByIdAsync(string transactionId) =>
        await _repository.GetByIdAsync(transactionId);

    public async Task<List<Transaction>> GetAllAsync() =>
        await _repository.GetAllAsync();

    public async Task<List<Transaction>> GetByAccountAsync(string accountId)
    {
        var all = await _repository.GetAllAsync();
        return all.Where(t => t.AccountId == accountId).ToList();
    }

    public async Task<Transaction?> UpdateAsync(string transactionId, UpdateTransactionDto dto) =>
        await _repository.UpdateAsync(transactionId, dto);

    public async Task<bool> DeleteAsync(string transactionId) =>
        await _repository.DeleteAsync(transactionId);
}