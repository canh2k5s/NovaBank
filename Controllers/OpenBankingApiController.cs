
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovaBank.Data;

namespace NovaBank.Controllers;

[ApiController]
[Route("api/openbanking")]
public class OpenBankingApiController : ControllerBase
{
    private readonly BankDbContext _db;

    public OpenBankingApiController(BankDbContext db)
    {
        _db = db;
    }

    [HttpGet("account/{accountNumber}")]
    public async Task<IActionResult> GetAccountSummary(string accountNumber)
    {
        var acc = await _db.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a =>
                a.AccountNumber == accountNumber &&
                a.Role == "Customer");

        if (acc == null)
            return NotFound(new { error = "Không tìm thấy tài khoản NovaBank." });

        return Ok(new
        {
            bankName = "NovaBank",
            accountNumber = acc.AccountNumber,
            holderName = acc.HolderName,
            balance = acc.Balance,
            currency = "VND",
            status = acc.Status,
            linkedMoneyCare = acc.MoneyCareUserId != null,
            moneyCareUserId = acc.MoneyCareUserId,
            linkCode = acc.MoneyCareLinkCode
        });
    }
}
