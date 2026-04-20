using TransactionHistory.Domain.Enum;

namespace TransactionHistory.Domain.Models;

public class CreateTransactionDto
{
    public string AccountId { get; set; } = string.Empty;
    public decimal Amount     { get; set; }
    public TransactionType Type      { get; set; }
}