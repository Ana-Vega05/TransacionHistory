using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TransactionHistory.Application.Interfaces;
using TransactionHistory.Domain.Entities;
using TransactionHistory.Domain.Enum;
using TransactionHistory.Domain.Models;

namespace TransactionHistory.Infrastructure.Repositories;

public class HBaseTransactionRepository : ITransactionRepository
{
    private readonly HttpClient _http;
    private readonly string     _baseUrl;
    private const    string     TABLE = "transactions";
    private const    string     CF    = "data";

    public HBaseTransactionRepository(IConfiguration config, HttpClient http)
    {
        _http    = http;
        _baseUrl = config["HBase:RestUrl"] ?? "http://localhost:8080";
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        var body = BuildCellSet(transaction.TransactionId, new Dictionary<string, string>
        {
            [$"{CF}:accountId"] = transaction.AccountId,
            [$"{CF}:amount"]    = transaction.Amount.ToString(),
            [$"{CF}:type"]      = transaction.Type.ToString(),
            [$"{CF}:createAt"]  = transaction.CreateAt
        });

        var request = new HttpRequestMessage(HttpMethod.Put,
            $"{_baseUrl}/{TABLE}/{Uri.EscapeDataString(transaction.TransactionId)}")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("Accept", "application/json");

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return transaction;
    }

    public async Task<Transaction?> GetByIdAsync(string transactionId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get,
            $"{_baseUrl}/{TABLE}/{Uri.EscapeDataString(transactionId)}");
        request.Headers.Add("Accept", "application/json");

        var response = await _http.SendAsync(request);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return ParseSingleRow(transactionId, json);
    }

    public async Task<List<Transaction>> GetAllAsync()
    {
        var request = new HttpRequestMessage(HttpMethod.Get,
            $"{_baseUrl}/{TABLE}/*");
        request.Headers.Add("Accept", "application/json");

        var response = await _http.SendAsync(request);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return [];
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return ParseMultipleRows(json);
    }

    public async Task<Transaction?> UpdateAsync(string transactionId, UpdateTransactionDto dto)
    {
        var existing = await GetByIdAsync(transactionId);
        if (existing is null) return null;

        var body = BuildCellSet(transactionId, new Dictionary<string, string>
        {
            [$"{CF}:amount"] = dto.Amount.ToString(),
            [$"{CF}:type"]   = dto.Type.ToString()
        });

        var request = new HttpRequestMessage(HttpMethod.Put,
            $"{_baseUrl}/{TABLE}/{Uri.EscapeDataString(transactionId)}")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("Accept", "application/json");

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await GetByIdAsync(transactionId);
    }

    public async Task<bool> DeleteAsync(string transactionId)
    {
        var existing = await GetByIdAsync(transactionId);
        if (existing is null) return false;

        var response = await _http.DeleteAsync(
            $"{_baseUrl}/{TABLE}/{Uri.EscapeDataString(transactionId)}");
        response.EnsureSuccessStatusCode();
        return true;
    }

    private static string ToBase64(string value) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

    private static string FromBase64(string value) =>
        Encoding.UTF8.GetString(Convert.FromBase64String(value));

    private static string BuildCellSet(string rowKey, Dictionary<string, string> columns)
    {
        var cells = columns.Select(c => new Dictionary<string, string>
        {
            ["column"] = ToBase64(c.Key),
            ["$"]      = ToBase64(c.Value)
        }).ToArray();

        var row = new Dictionary<string, object>
        {
            ["key"]  = ToBase64(rowKey),
            ["Cell"] = cells
        };

        var cellSet = new Dictionary<string, object>
        {
            ["Row"] = new[] { row }
        };

        return JsonSerializer.Serialize(cellSet);
    }

    private static Transaction ParseSingleRow(string rowKey, string json)
    {
        using var doc  = JsonDocument.Parse(json);
        var       rows = doc.RootElement.GetProperty("Row");
        return MapRow(rowKey, rows[0]);
    }

    private static List<Transaction> ParseMultipleRows(string json)
    {
        var result = new List<Transaction>();
        using var doc  = JsonDocument.Parse(json);
        var       rows = doc.RootElement.GetProperty("Row");

        foreach (var row in rows.EnumerateArray())
        {
            var rowKey = FromBase64(row.GetProperty("key").GetString()!);
            result.Add(MapRow(rowKey, row));
        }

        return result;
    }

    private static Transaction MapRow(string rowKey, JsonElement row)
    {
        var cols = new Dictionary<string, string>();

        foreach (var cell in row.GetProperty("Cell").EnumerateArray())
        {
            var col = FromBase64(cell.GetProperty("column").GetString()!);
            var val = FromBase64(cell.GetProperty("$").GetString()!);
            cols[col] = val;
        }

        return new Transaction
        {
            TransactionId = rowKey,
            AccountId     = cols.GetValueOrDefault($"{CF}:accountId", ""),
            Amount        = decimal.TryParse(
                                cols.GetValueOrDefault($"{CF}:amount"),
                                out var m) ? m : 0,
            Type          = Enum.TryParse<TransactionType>(
                                cols.GetValueOrDefault($"{CF}:type"),
                                out var t) ? t : TransactionType.Debit,
            CreateAt      = cols.GetValueOrDefault($"{CF}:createAt", "")
        };
    }
}