namespace TransactionHistory.Domain.Models;

public class HBaseRow
{
    public string key { get; set; }
    public List<HBaseCell> Cell { get; set; }
}