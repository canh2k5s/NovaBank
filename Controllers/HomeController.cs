using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using NovaBank.Models;
using NovaBank.Services;
using Microsoft.EntityFrameworkCore;
using NovaBank.Data;
namespace NovaBank.Controllers;
using Microsoft.Data.SqlClient;
public class HomeController : Controller
{
    private readonly MockBankService _bank;
private readonly BankDbContext _db;
private readonly IConfiguration _configuration;

public HomeController(
    MockBankService bank,
    BankDbContext db,
    IConfiguration configuration)
{
    _bank = bank;
    _db = db;
    _configuration = configuration;
}

   private BankAccount? GetCurrentCustomer()
{
    var id = HttpContext.Session.GetInt32("AccountId");
    if (id == null) return null;

    var acc = _db.BankAccounts
        .AsNoTracking()
        .FirstOrDefault(a => a.Id == id.Value);

    if (acc == null || acc.Role != "Customer" || acc.Status != "Active")
        return null;

    return acc;
}

   public IActionResult Index()
{
    var role = HttpContext.Session.GetString("Role");

    if (role == "Admin")
        return RedirectToAction("Index", "Admin");

    var acc = GetCurrentCustomer();

    if (acc == null)
        return RedirectToAction("Login", "Account");

    // Kiểm tra tài khoản có thuộc dữ liệu demo hay không
    var mockAccount = _bank.GetAccountById(acc.Id);

    if (mockAccount != null &&
        mockAccount.AccountNumber == acc.AccountNumber)
    {
        // Giữ nguyên dashboard cũ cho tài khoản demo
        var oldVm = _bank.GetUserDashboard(acc.Id);
        return View(oldVm);
    }

    // Dashboard cho tài khoản lấy từ SQL Server
    var now = DateTime.Now;

    var labels = new List<string>();

    for (int i = 5; i >= 0; i--)
    {
        var date = now.AddMonths(-i);
        labels.Add($"T{date.Month}/{date.Year % 100}");
    }

    var recipients = _db.BankAccounts
        .AsNoTracking()
        .Where(a =>
            a.Role == "Customer" &&
            a.Status == "Active" &&
            a.Id != acc.Id)
        .OrderBy(a => a.HolderName)
        .Take(4)
        .ToList();

    var vm = new UserDashboardViewModel
    {
        Account = acc,
        RecentTransactions = new List<BankTransaction>(),
        Connection = null,
        MonthlyIncome = 0,
        MonthlyExpense = 0,
        UnsyncedCount = 0,
        ChartLabels = labels,
        ChartIncome = Enumerable.Repeat(0m, 6).ToList(),
        ChartExpense = Enumerable.Repeat(0m, 6).ToList(),
        QuickRecipients = recipients
    };

    return View(vm);
}

    [HttpGet]
    public IActionResult Transfer(string? toAccount = null, string? recipientName = null)
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        ViewBag.Account = acc;
        ViewBag.QuickRecipients = _bank.GetCustomerAccounts()
            .Where(a => a.Id != acc.Id && a.Status == "Active")
            .ToList();

        var vm = new TransferViewModel
        {
            ToAccountNumber = toAccount ?? string.Empty,
            RecipientName = recipientName ?? string.Empty,
            BankName = "NovaBank"
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Transfer(TransferViewModel model)
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid)
        {
            ViewBag.Account = acc;
            ViewBag.QuickRecipients = _bank.GetCustomerAccounts()
                .Where(a => a.Id != acc.Id && a.Status == "Active")
                .ToList();
            return View(model);
        }

        var (success, message) = _bank.TransferMoney(acc.Id, model);
        if (!success)
        {
            TempData["ToastError"] = message;
            ViewBag.Account = acc;
            ViewBag.QuickRecipients = _bank.GetCustomerAccounts()
                .Where(a => a.Id != acc.Id && a.Status == "Active")
                .ToList();
            return View(model);
        }

        TempData["ToastSuccess"] = message;
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Deposit(DepositViewModel model)
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        if (model.Amount < 10000)
        {
            TempData["ToastError"] = "Số tiền nạp tối thiểu là 10,000 ₫.";
            return RedirectToAction("Transfer");
        }

        var (success, message) = _bank.DepositMoney(acc.Id, model);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("Index");
    }

    public IActionResult Transactions(string? search, string? direction = "All", string? sync = "All")
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var list = _bank.GetTransactionsForAccount(acc.AccountNumber, search, direction, sync);
        ViewBag.Account = acc;
        ViewBag.Search = search;
        ViewBag.Direction = direction;
        ViewBag.Sync = sync;
        return View(list);
    }

    public IActionResult ExportCsv()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var list = _bank.GetTransactionsForAccount(acc.AccountNumber);
        var sb = new StringBuilder();
        sb.AppendLine("MaGD,ThoiGian,Loai,DanhMuc,DoiTac,NganHang,SoTien,TrangThai,DongBoMoneyCare,NoiDung");
        foreach (var t in list)
        {
            var signedAmount = t.Direction == "Income" ? t.Amount : -t.Amount;
            sb.AppendLine($"\"{t.ReferenceCode}\",\"{t.CreatedAt:yyyy-MM-dd HH:mm}\",\"{t.Direction}\",\"{t.CategoryHint}\",\"{t.CounterpartyName}\",\"{t.CounterpartyBank}\",{signedAmount},\"{t.Status}\",\"{(t.SyncedToMoneyCare ? "Da dong bo" : "Chua dong bo")}\",\"{t.Description.Replace("\"", "'")}\"");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"NovaBank_SaoKe_{DateTime.Now:yyyyMMdd}.csv");
    }

    public IActionResult Cards()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");
        return View(acc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleCardFreeze()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.ToggleCardFreeze(acc.Id);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("Cards");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateDailyLimit(decimal dailyLimit)
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.UpdateDailyLimit(acc.Id, dailyLimit);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("Cards");
    }

    public IActionResult MoneyCareLink()
{
    var acc = GetCurrentCustomer();
    if (acc == null)
        return RedirectToAction("Login", "Account");

    // Trạng thái liên kết thực tế lấy từ SQL
    ViewBag.IsMoneyCareLinked = acc.MoneyCareUserId != null;

    ViewBag.Account = acc;
    ViewBag.Transactions = _bank
        .GetTransactionsForAccount(acc.AccountNumber)
        .Take(8)
        .ToList();

    var conn = _bank.GetConnectionForAccount(acc.AccountNumber);

    return View(conn);
}

    
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult ConnectMoneyCare(string moneyCareEmail, string webhookUrl)
{
   var accountId = HttpContext.Session.GetInt32("AccountId");

if (accountId == null)
    return RedirectToAction("Login", "Account");

var acc = _db.BankAccounts.FirstOrDefault(a =>
    a.Id == accountId.Value &&
    a.Role == "Customer" &&
    a.Status == "Active");

if (acc == null)
    return RedirectToAction("Login", "Account");

    try
    {
        var connectionString = _configuration.GetConnectionString("MoneyCareConnection");

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using var command = new SqlCommand(
            "SELECT UserId FROM dbo.NguoiDung WHERE Email = @Email",
            connection);

        command.Parameters.AddWithValue("@Email", moneyCareEmail.Trim());

        var result = command.ExecuteScalar();

        if (result == null)
        {
            TempData["ToastError"] = "Email không tồn tại trong MoneyCare.";
            return RedirectToAction("MoneyCareLink");
        }

        int moneyCareUserId = Convert.ToInt32(result);

        acc.MoneyCareUserId = moneyCareUserId;
        acc.MoneyCareEmail = moneyCareEmail.Trim();
        acc.LinkedMoneyCare = true;

        if (string.IsNullOrWhiteSpace(acc.MoneyCareLinkCode))
            acc.MoneyCareLinkCode = $"NVB-MC-{acc.AccountNumber}";

        _db.SaveChanges();

        TempData["ToastSuccess"] = "Liên kết NovaBank với MoneyCare thành công!";
    }
    catch (Exception)
    {
        TempData["ToastError"] = "Không thể kết nối MoneyCare. Vui lòng kiểm tra cấu hình.";
    }

    return RedirectToAction("MoneyCareLink");
}


    
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult DisconnectMoneyCare()
{
   var accountId = HttpContext.Session.GetInt32("AccountId");

if (accountId == null)
    return RedirectToAction("Login", "Account");

var acc = _db.BankAccounts.FirstOrDefault(a =>
    a.Id == accountId.Value &&
    a.Role == "Customer" &&
    a.Status == "Active");

if (acc == null)
    return RedirectToAction("Login", "Account");
    try
    {
        acc.MoneyCareUserId = null;
        acc.MoneyCareEmail = null;
        acc.LinkedMoneyCare = false;
        acc.MoneyCareLinkCode = string.Empty;

        _db.SaveChanges();

        TempData["ToastSuccess"] = "Đã ngắt liên kết với MoneyCare.";
    }
    catch (Exception)
    {
        TempData["ToastError"] = "Không thể ngắt liên kết. Vui lòng thử lại.";
    }

    return RedirectToAction("MoneyCareLink");
}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleAutoSync()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.ToggleAutoSync(acc.Id);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("MoneyCareLink");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SyncNow()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        var (success, message) = _bank.SyncTransactionsToMoneyCare(acc.Id);
        TempData[success ? "ToastSuccess" : "ToastError"] = message;
        return RedirectToAction("MoneyCareLink");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Xem thông tin cá nhân
    [HttpGet]
   
// Xem thông tin cá nhân
[HttpGet]
public IActionResult Profile()
{
    var acc = GetCurrentCustomer();
    if (acc == null) return RedirectToAction("Login", "Account");

    var model = new ProfileViewModel
    {
        HolderName = acc.HolderName,
        Email = acc.Email,
        Phone = acc.Phone,
        DateOfBirth = acc.DateOfBirth,
        Gender = acc.Gender,
        Address = acc.Address,

        IdentityNumber = acc.IdentityNumber,
        KycStatus = acc.KycStatus,
        AccountNumber = acc.AccountNumber,
        Username = acc.Username,
        CreatedAt = acc.CreatedAt,
        AccountTier = acc.AccountTier,
        Status = acc.Status,
        Balance = acc.Balance,
        DailyTransferLimit = acc.DailyTransferLimit,
        CardFrozen = acc.CardFrozen,
        LinkedMoneyCare = acc.LinkedMoneyCare
    };

    return View(model);
}

// Cập nhật thông tin cá nhân
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Profile(ProfileViewModel model)
{
    var acc = GetCurrentCustomer();
    if (acc == null) return RedirectToAction("Login", "Account");

    if (!ModelState.IsValid)
        return View(model);

// Kiểm tra tài khoản có trong dữ liệu SQL Server
var sqlAccount = _db.BankAccounts
    .FirstOrDefault(a => a.Id == acc.Id);

if (sqlAccount != null)
{
    // Kiểm tra email đã được tài khoản khác sử dụng chưa
    var emailExists = _db.BankAccounts.Any(a =>
        a.Id != acc.Id &&
        a.Email == model.Email.Trim());

    if (emailExists)
    {
        ModelState.AddModelError("Email", "Email này đã được sử dụng.");
        return View(model);
    }

    sqlAccount.HolderName = model.HolderName.Trim();
    sqlAccount.AccountHolderName = model.HolderName.Trim();
    sqlAccount.Email = model.Email.Trim();
    sqlAccount.Phone = model.Phone?.Trim() ?? "";

    _db.SaveChanges();

    HttpContext.Session.SetString("HolderName", sqlAccount.HolderName);

    TempData["ToastSuccess"] = "Cập nhật thông tin thành công!";
    return RedirectToAction("Profile");
}

// Tài khoản demo vẫn sử dụng cách lưu cũ
var (success, message) = _bank.UpdateCustomerProfile(
    acc.Id,
    model.HolderName,
    model.Email,
    model.Phone,
    model.DateOfBirth,
    model.Gender,
    model.Address
);

TempData[success ? "ToastSuccess" : "ToastError"] = message;

if (success)
{
    HttpContext.Session.SetString("HolderName", model.HolderName.Trim());
    return RedirectToAction("Profile");
}
    return View(model);
}


    // Hiển thị trang đổi mật khẩu
    [HttpGet]
    public IActionResult ChangePassword()
    {
        var acc = GetCurrentCustomer();
        if (acc == null) return RedirectToAction("Login", "Account");

        return View(new ChangePasswordViewModel());
    }

    // Xử lý đổi mật khẩu
    [HttpPost]
[ValidateAntiForgeryToken]
public IActionResult ChangePassword(ChangePasswordViewModel model)
{
    var acc = GetCurrentCustomer();

    if (acc == null)
        return RedirectToAction("Login", "Account");

    if (!ModelState.IsValid)
        return View(model);

    // Tìm tài khoản trong SQL Server
    var sqlAccount = _db.BankAccounts
        .FirstOrDefault(a => a.Id == acc.Id);

    if (sqlAccount != null)
    {
        // Kiểm tra mật khẩu hiện tại
        if (sqlAccount.Password != model.CurrentPassword)
        {
            ModelState.AddModelError(
                "CurrentPassword",
                "Mật khẩu hiện tại không chính xác."
            );

            return View(model);
        }

        // Cập nhật mật khẩu mới
        sqlAccount.Password = model.NewPassword;

        _db.SaveChanges();

        TempData["ToastSuccess"] = "Đổi mật khẩu thành công!";
        return RedirectToAction("ChangePassword");
    }

    // Tài khoản demo tiếp tục sử dụng MockBankService
    var (success, message) = _bank.ChangeCustomerPassword(
        acc.Id,
        model.CurrentPassword,
        model.NewPassword
    );

    TempData[success ? "ToastSuccess" : "ToastError"] = message;

    if (success)
        return RedirectToAction("ChangePassword");

    return View(model);
}
[HttpGet]
public async Task<IActionResult> TestDatabase()
{
    try
    {
        bool connected = await _db.Database.CanConnectAsync();

        if (connected)
            return Content("Ket noi SQL Server thanh cong!");

        return Content("Khong the ket noi SQL Server.");
    }
    catch (Exception ex)
    {
        return Content("Loi ket noi: " + ex.Message);
    }
}
// Kiểm tra đọc dữ liệu tài khoản từ SQL Server
[HttpGet]
public async Task<IActionResult> TestReadAccounts()
{
    try
    {
        var accounts = await _db.BankAccounts
            .AsNoTracking()
            .Select(a => new
            {
                a.Id,
                a.Username,
                a.HolderName,
                a.Role,
                a.Status
            })
            .Take(10)
            .ToListAsync();

        return Json(new
        {
            Success = true,
            TotalDisplayed = accounts.Count,
            Accounts = accounts
        });
    }
    catch (Exception ex)
    {
        return Content("Loi doc du lieu: " + ex.Message);
    }
}
}
