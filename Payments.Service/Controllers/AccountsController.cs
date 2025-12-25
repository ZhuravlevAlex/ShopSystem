using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Payments.Service.Data;
using Payments.Service.Models;

namespace Payments.Service.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly PaymentsDbContext _context;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(PaymentsDbContext context, ILogger<AccountsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequest request)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Balance = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();

        return Ok(new AccountResponse
        {
            Id = account.Id,
            UserId = account.UserId,
            Balance = account.Balance,
            CreatedAt = account.CreatedAt
        });
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetAccount(Guid userId)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.UserId == userId);

        if (account == null)
            return NotFound(new { error = "Account not found" });

        return Ok(new AccountResponse
        {
            Id = account.Id,
            UserId = account.UserId,
            Balance = account.Balance,
            CreatedAt = account.CreatedAt
        });
    }

    [HttpPost("topup")]
    public async Task<IActionResult> TopUp([FromBody] TopUpRequest request)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.UserId == request.UserId);

        if (account == null)
            return NotFound(new { error = "Account not found" });

        account.Balance += request.Amount;
        await _context.SaveChangesAsync();

        return Ok(new AccountResponse
        {
            Id = account.Id,
            UserId = account.UserId,
            Balance = account.Balance,
            CreatedAt = account.CreatedAt
        });
    }
}