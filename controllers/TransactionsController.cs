using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BankApi.Data;
using BankApi.Models;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly BankContext _context;
    public TransactionsController(BankContext context) => _context = context;

    public class TransferDto
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferDto dto)
    {
        if (dto.Amount <= 0) return BadRequest("Amount must be positive.");

        // Use EF Core database transaction for atomic updates. See EF Core transaction docs. :contentReference[oaicite:6]{index=6}
        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var from = await _context.Accounts.FindAsync(dto.FromAccountId);
            var to = await _context.Accounts.FindAsync(dto.ToAccountId);

            if (from == null || to == null) return NotFound("Account not found.");
            if (from.Balance < dto.Amount) return BadRequest("Insufficient funds.");

            from.Balance -= dto.Amount;
            to.Balance += dto.Amount;

            var record = new TransactionRecord
            {
                FromAccountId = from.Id,
                ToAccountId = to.Id,
                Amount = dto.Amount,
                TransactionType = "Transfer",
                Timestamp = DateTime.UtcNow
            };

            _context.Transactions.Add(record);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(record);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return StatusCode(500, ex.Message);
        }
    }
}
