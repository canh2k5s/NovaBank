using Microsoft.AspNetCore.Mvc;
using NovaBank.Models;
using NovaBank.Services;
using Microsoft.EntityFrameworkCore;
using NovaBank.Data;

namespace NovaBank.Controllers;

public class AccountController : Controller
{
    private readonly MockBankService _bank;
private readonly BankDbContext _db;

public AccountController(MockBankService bank, BankDbContext db)
{
    _bank = bank;
    _db = db;
}

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetInt32("AccountId") != null)
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin" ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Home");
        }
        return View(new LoginViewModel());
    }

   
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    // Tìm tài khoản trực tiếp trong SQL Server
    var account = await _db.BankAccounts
        .AsNoTracking()
        .FirstOrDefaultAsync(a => a.Username == model.Username);

    if (account == null || account.Password != model.Password)
    {
        ModelState.AddModelError(
            string.Empty,
            "Tên đăng nhập hoặc mật khẩu không chính xác."
        );
        return View(model);
    }

    // Kiểm tra trạng thái tài khoản
    if (account.Status != "Active")
    {
        ModelState.AddModelError(
            string.Empty,
            "Tài khoản này đang bị khóa hoặc chưa được kích hoạt. Vui lòng liên hệ quản trị viên NovaBank."
        );
        return View(model);
    }

    SignInSession(account);

    TempData["ToastSuccess"] =
        $"Chào mừng {account.HolderName} quay trở lại NovaBank!";

    return account.Role == "Admin"
        ? RedirectToAction("Index", "Admin")
        : RedirectToAction("Index", "Home");
}

    
[HttpGet]
public async Task<IActionResult> QuickLogin(string role = "Customer")
{
    var username = role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
        ? "admin"
        : "an_demo";

    var acc = await _db.BankAccounts
        .AsNoTracking()
        .FirstOrDefaultAsync(a => a.Username == username);

    if (acc == null || acc.Status != "Active")
        return RedirectToAction("Login");

    SignInSession(acc);

    TempData["ToastSuccess"] = role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
        ? "Đăng nhập nhanh vào Cổng Quản Trị NovaBank."
        : "Đăng nhập nhanh vào tài khoản Nguyễn Văn An.";

    return acc.Role == "Admin"
        ? RedirectToAction("Index", "Admin")
        : RedirectToAction("Index", "Home");
}


    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(RegisterViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    // Chuẩn hóa dữ liệu đầu vào
    model.Username = model.Username.Trim();
    model.Email = model.Email.Trim();
    model.HolderName = model.HolderName.Trim();
    model.Phone = model.Phone.Trim();

    // Kiểm tra username đã tồn tại
    if (await _db.BankAccounts.AnyAsync(a => a.Username == model.Username))
    {
        ModelState.AddModelError(nameof(model.Username),
            "Tên đăng nhập đã được sử dụng.");
        return View(model);
    }

    // Kiểm tra email đã tồn tại
    if (await _db.BankAccounts.AnyAsync(a => a.Email == model.Email))
    {
        ModelState.AddModelError(nameof(model.Email),
            "Email đã được sử dụng.");
        return View(model);
    }

    // Chỉ chấp nhận các hạng tài khoản hợp lệ
    var validTiers = new[] { "Standard", "Priority", "Platinum" };
    var tier = validTiers.Contains(model.AccountTier)
        ? model.AccountTier
        : "Standard";

    // Tạo số tài khoản chưa được sử dụng
    string accountNumber;
    do
    {
        accountNumber = Random.Shared.Next(19000000, 20000000).ToString();
    }
    while (await _db.BankAccounts.AnyAsync(
        a => a.AccountNumber == accountNumber));

    var account = new BankAccount
    {
        AccountNumber = accountNumber,
        HolderName = model.HolderName,
        AccountHolderName = model.HolderName,
        Email = model.Email,
        Phone = model.Phone,
        Username = model.Username,
        Password = model.Password,
        Role = "Customer",
        Balance = 0,
        AccountTier = tier,
        Status = "Active",
        DailyTransferLimit = 100_000_000m,
        CreatedAt = DateTime.Now
    };

    try
    {
        _db.BankAccounts.Add(account);
        await _db.SaveChangesAsync();
    }
    catch (DbUpdateException)
    {
        ModelState.AddModelError(string.Empty,
            "Không thể tạo tài khoản. Vui lòng kiểm tra lại thông tin.");
        return View(model);
    }

    SignInSession(account);

    TempData["ToastSuccess"] =
        $"Đăng ký thành công! Số tài khoản của bạn là {account.AccountNumber}.";

    return RedirectToAction("Index", "Home");
}

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["ToastSuccess"] = "Bạn đã đăng xuất an toàn khỏi NovaBank.";
        return RedirectToAction("Login");
    }

        private void SignInSession(BankAccount account)
    {
        HttpContext.Session.SetInt32("AccountId", account.Id);
        HttpContext.Session.SetString("HolderName", account.HolderName);
        HttpContext.Session.SetString("AccountNumber", account.AccountNumber);
        HttpContext.Session.SetString("Role", account.Role);
        HttpContext.Session.SetString("AccountTier", account.AccountTier);
    }
}
