using TransactionHistory.Domain.Enum;

namespace TransactionHistory.Domain.Models;

public class UpdateTransactionDto
{
    public decimal         Amount { get; set; }
    public TransactionType Type  { get; set; }
}