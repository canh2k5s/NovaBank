
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NovaBank.Models;
using NovaBank.Services;
using NovaBank.Data;

namespace NovaBank.Controllers;

public class AdminController : Controller
{

    private readonly MockBankService _bank;
    private readonly BankDbContext _db;

    public AdminController(MockBankService bank, BankDbContext db)
    {
        _bank = bank;
        _db = db;
    }

    private bool IsAdmin()
    {
        return HttpContext.Session.GetString("Role") == "Admin";
    }

    public IActionResult Index()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        return View(_bank.GetAdminDashboard());
    }

    // Danh sách tài khoản từ SQL
    public IActionResult Accounts(string? search, string? status = "All", string? tier = "All")
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var query = _db.BankAccounts
            .AsNoTracking()
            .Where(a => a.Role == "Customer");

        if (!string.IsNullOrWhiteSpace(search))
        {
            string q = search.Trim();
            query = query.Where(a =>
                a.HolderName.Contains(q) ||
                a.AccountNumber.Contains(q) ||
                a.Email.Contains(q) ||
                a.Username.Contains(q));
        }

        if (status != "All")
            query = query.Where(a => a.Status == status);

        if (tier != "All")
            query = query.Where(a => a.AccountTier == tier);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Tier = tier;

        return View(query.OrderByDescending(a => a.CreatedAt).ToList());
    }

    // Tạo tài khoản
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateAccount(AdminCreateAccountViewModel model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid || model.InitialBalance < 0)
        {
            TempData["ToastError"] = "Thông tin tài khoản không hợp lệ.";
            return RedirectToAction(nameof(Accounts));
        }

        if (_db.BankAccounts.Any(a =>
            a.Username == model.Username || a.Email == model.Email))
        {
            TempData["ToastError"] = "Username hoặc email đã tồn tại.";
            return RedirectToAction(nameof(Accounts));
        }

        string accountNumber;
        do
        {
            accountNumber = Random.Shared.Next(10_000_000, 99_999_999).ToString();
        }
        while (_db.BankAccounts.Any(a => a.AccountNumber == accountNumber));

        var account = new BankAccount
        {
            AccountNumber = accountNumber,
            HolderName = model.HolderName.Trim(),
            AccountHolderName = model.HolderName.Trim(),
            Email = model.Email.Trim(),
            Phone = model.Phone?.Trim() ?? "",
            Username = model.Username.Trim(),
            Password = model.Password,
            Role = "Customer",
            Balance = model.InitialBalance,
            AccountTier = model.AccountTier,
            Status = "Active",
            CreatedAt = DateTime.Now,
            DailyTransferLimit = 100_000_000m
        };

        _db.BankAccounts.Add(account);
        _db.SaveChanges();

        TempData["ToastSuccess"] = $"Tạo tài khoản thành công. Số tài khoản: {accountNumber}";
        return RedirectToAction(nameof(Accounts));
    }

    // Chỉnh sửa thông tin tài khoản
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditAccount(
        int accountId, string holderName, string email,
        string phone, string accountTier)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var account = _db.BankAccounts.FirstOrDefault(a => a.Id == accountId);

        if (account == null || account.Role != "Customer")
        {
            TempData["ToastError"] = "Không tìm thấy tài khoản.";
            return RedirectToAction(nameof(Accounts));
        }

        if (string.IsNullOrWhiteSpace(holderName) ||
            string.IsNullOrWhiteSpace(email) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
        {
            TempData["ToastError"] = "Họ tên hoặc email không hợp lệ.";
            return RedirectToAction(nameof(Accounts));
        }

        if (_db.BankAccounts.Any(a => a.Id != accountId && a.Email == email))
        {
            TempData["ToastError"] = "Email đã được sử dụng.";
            return RedirectToAction(nameof(Accounts));
        }

        account.HolderName = holderName.Trim();
        account.AccountHolderName = holderName.Trim();
        account.Email = email.Trim();
        account.Phone = phone?.Trim() ?? "";
        account.AccountTier = accountTier;

        _db.SaveChanges();

        TempData["ToastSuccess"] = "Cập nhật tài khoản thành công.";
        return RedirectToAction(nameof(Accounts));
    }

    // Khóa / mở khóa tài khoản SQL
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleLock(int accountId)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var account = _db.BankAccounts.FirstOrDefault(a => a.Id == accountId);

        if (account == null || account.Role != "Customer")
        {
            TempData["ToastError"] = "Không tìm thấy tài khoản.";
            return RedirectToAction(nameof(Accounts));
        }

        account.Status = account.Status == "Active" ? "Locked" : "Active";
        _db.SaveChanges();

        TempData["ToastSuccess"] = account.Status == "Locked"
            ? "Đã khóa tài khoản."
            : "Đã mở khóa tài khoản.";

        return RedirectToAction(nameof(Accounts));
    }

    // Điều chỉnh số dư
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AdjustBalance(int accountId, decimal amount, string reason)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var account = _db.BankAccounts.FirstOrDefault(a => a.Id == accountId);

        if (account == null || account.Role != "Customer")
        {
            TempData["ToastError"] = "Không tìm thấy tài khoản.";
            return RedirectToAction(nameof(Accounts));
        }

        if (amount == 0 || account.Balance + amount < 0 ||
            string.IsNullOrWhiteSpace(reason))
        {
            TempData["ToastError"] = "Số tiền hoặc lý do điều chỉnh không hợp lệ.";
            return RedirectToAction(nameof(Accounts));
        }

        account.Balance += amount;
        _db.SaveChanges();

        TempData["ToastSuccess"] = "Đã cập nhật số dư tài khoản.";
        return RedirectToAction(nameof(Accounts));
    }

    public IActionResult Transactions(string? search, string? status = "All", string? direction = "All")
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var list = _bank.GetAllTransactions(search, status, direction);
        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Direction = direction;
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateTransactionStatus(int txId, string newStatus)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.AdminUpdateTransactionStatus(txId, newStatus);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("Transactions");
    }

    public IActionResult Connections()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        return View(_bank.GetAllConnections());
    }

    [HttpPost]
    public IActionResult ToggleConnection(int connId)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.AdminToggleConnectionStatus(connId);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("Connections");
    }
}
