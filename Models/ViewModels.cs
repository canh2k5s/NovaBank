using System.ComponentModel.DataAnnotations;

namespace NovaBank.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100)]
    public string HolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(40, MinimumLength = 4, ErrorMessage = "Tên đăng nhập từ 4 đến 40 ký tự.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string AccountTier { get; set; } = "Standard";
}

public class TransferViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập số tài khoản người nhận.")]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
    public string RecipientName { get; set; } = string.Empty;

    public string BankName { get; set; } = "NovaBank";

    [Required(ErrorMessage = "Vui lòng nhập số tiền.")]
    [Range(1000, 500_000_000, ErrorMessage = "Số tiền phải từ 1,000 ₫ đến 500,000,000 ₫.")]
    public decimal Amount { get; set; }

    public string CategoryHint { get; set; } = "Chuyển khoản";

    [Required(ErrorMessage = "Vui lòng nhập nội dung chuyển khoản.")]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
}

public class DepositViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập số tiền nạp.")]
    [Range(10000, 500_000_000, ErrorMessage = "Số tiền nạp từ 10,000 ₫ đến 500,000,000 ₫.")]
    public decimal Amount { get; set; }

    public string Source { get; set; } = "Lương tháng";
    public string CategoryHint { get; set; } = "Lương";
    public string Description { get; set; } = "Nhận tiền vào tài khoản NovaBank";
}

public class UserDashboardViewModel
{
    public BankAccount Account { get; set; } = new();
    public List<BankTransaction> RecentTransactions { get; set; } = new();
    public MoneyCareConnection? Connection { get; set; }
    public decimal MonthlyIncome { get; set; }
    public decimal MonthlyExpense { get; set; }
    public int UnsyncedCount { get; set; }
    public List<string> ChartLabels { get; set; } = new();
    public List<decimal> ChartIncome { get; set; } = new();
    public List<decimal> ChartExpense { get; set; } = new();
    public List<BankAccount> QuickRecipients { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int ActiveCustomers { get; set; }
    public int LockedCustomers { get; set; }
    public decimal TotalSystemBalance { get; set; }
    public int TotalTransactions { get; set; }
    public decimal TodayVolume { get; set; }
    public int FlaggedCount { get; set; }
    public int LinkedMoneyCareCount { get; set; }

    public List<BankAccount> Accounts { get; set; } = new();
    public List<BankTransaction> RecentTransactions { get; set; } = new();
    public List<MoneyCareConnection> Connections { get; set; } = new();

    public List<string> VolumeLabels { get; set; } = new();
    public List<decimal> VolumeValues { get; set; } = new();
    public List<string> TierLabels { get; set; } = new();
    public List<int> TierCounts { get; set; } = new();
}

public class AdminCreateAccountViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    public string HolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string Password { get; set; } = "123456";

    public decimal InitialBalance { get; set; } = 5_000_000m;
    public string AccountTier { get; set; } = "Standard";
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}


public class ProfileViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    public string HolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string Gender { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string IdentityNumber { get; set; } = string.Empty;

    public string KycStatus { get; set; } = "Unverified";

    // Thông tin chỉ xem
    public string AccountNumber { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string AccountTier { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public decimal DailyTransferLimit { get; set; }

    public bool CardFrozen { get; set; }

    public bool LinkedMoneyCare { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [MinLength(6, ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
    [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

