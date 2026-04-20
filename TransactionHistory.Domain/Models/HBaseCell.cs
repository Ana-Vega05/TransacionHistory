using System.Text.Json.Serialization;

namespace TransactionHistory.Domain.Models;

public class HBaseCell
{
    public string column { get; set; }
    public long timestamp { get; set; }
    [JsonPropertyName("$")]
    public string Value { get; set; }}