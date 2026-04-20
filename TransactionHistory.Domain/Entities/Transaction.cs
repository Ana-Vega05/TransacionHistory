using TransactionHistory.Domain.Enum;

namespace TransactionHistory.Domain.Entities;

public class Transaction
{
    public string          TransactionId { get; set; } = string.Empty;
    public string          AccountId     { get; set; } = string.Empty;
    public decimal         Amount         { get; set; }
    public TransactionType Type          { get; set; }
    public string          CreateAt     { get; set; } = string.Empty;
}