using Microsoft.AspNetCore.Mvc;
using TransactionHistory.Application.Services;
using TransactionHistory.Domain.Entities;
using TransactionHistory.Domain.Models;

namespace TransactionHistory.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _service;

    public TransactionsController(TransactionService service) => _service = service;

    /// <summary>Get All transactions</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Transaction>), 200)]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    /// <summary>Get transaction by ID</summary>
    [HttpGet("{transactionId}")]
    [ProducesResponseType(typeof(Transaction), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(string transactionId)
    {
        var t = await _service.GetByIdAsync(transactionId);
        return t is null ? NotFound() : Ok(t);
    }

    /// <summary>Get All an account transactions</summary>
    [HttpGet("account/{accountId}")]
    [ProducesResponseType(typeof(List<Transaction>), 200)]
    public async Task<IActionResult> GetByAccount(string accountId) =>
        Ok(await _service.GetByAccountAsync(accountId));

    /// <summary>Register a new transaction</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Transaction), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AccountId))
            return BadRequest("The AccountId field is required.");
        if (dto.Amount <= 0)
            return BadRequest("The amount must be greater than 0.");

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),
            new { transactionId = created.TransactionId }, created);
    }

    /// <summary>Updates the amount and type of an existing transaction.</summary>
    [HttpPut("{transactionId}")]
    [ProducesResponseType(typeof(Transaction), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(string transactionId, [FromBody] UpdateTransactionDto dto)
    {
        if (dto.Amount <= 0)
            return BadRequest("The amount must be greater than 0.");

        var updated = await _service.UpdateAsync(transactionId, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Delete transaction by ID</summary>
    [HttpDelete("{transactionId}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(string transactionId) =>
        await _service.DeleteAsync(transactionId) ? NoContent() : NotFound();
}