using NovaBank.Models;

namespace NovaBank.Services;

public class MockBankService
{
    private readonly object _lock = new();
    private readonly List<BankAccount> _accounts = new();
    private readonly List<BankTransaction> _transactions = new();
    private readonly List<MoneyCareConnection> _connections = new();

    private int _nextAccountId = 1;
    private int _nextTxId = 1;
    private int _nextConnId = 1;

    public MockBankService()
    {
        SeedData();
    }

    private void SeedData()
    {
        var now = DateTime.Now;

        // Admin account (khớp NovaBankDB.sql)
        _accounts.Add(new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19000000",
            HolderName = "Quản Trị Viên NovaBank",
            Email = "admin@novabank.vn",
            Phone = "0901000001",
            Username = "admin",
            Password = "admin123",
            Role = "Admin",
            Balance = 0,
            AccountTier = "Platinum",
            Status = "Active",
            CreatedAt = new DateTime(2026, 1, 1, 8, 0, 0),
            CardNumber = "4532000000000001",
            CardExpiry = "12/29",
            CardCvv = "999",
            MoneyCareLinkCode = "NVB-ADMIN-ROOT"
        });

        // Demo Customers khớp 100% với MoneyCareDB.dbo.NguoiDung & TaiKhoanBankSim
        var kh1 = new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19001001",
            HolderName = "Nguyễn Văn An",
            Email = "an.demo@example.com",
            Phone = "0912345678",
            Username = "an_demo",
            Password = "123456",
            Role = "Customer",
            Balance = 25_000_000m,
            AccountTier = "Priority",
            Status = "Active",
            CreatedAt = new DateTime(2026, 11, 6, 10, 13, 14),
            CardNumber = "4532886810017741",
            CardExpiry = "09/29",
            CardCvv = "418",
            DailyTransferLimit = 200_000_000m,
            LinkedMoneyCare = true,
            MoneyCareLinkCode = "NVB-MC-1001",
            MoneyCareEmail = "an.demo@example.com"
        };

        var kh2 = new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19001002",
            HolderName = "Trần Thị Bình",
            Email = "binh.demo@example.com",
            Phone = "0987654321",
            Username = "binh_demo",
            Password = "123456",
            Role = "Customer",
            Balance = 18_500_000m,
            AccountTier = "Standard",
            Status = "Active",
            CreatedAt = new DateTime(2026, 11, 6, 10, 13, 14),
            CardNumber = "4532886810023302",
            CardExpiry = "04/29",
            CardCvv = "729",
            DailyTransferLimit = 100_000_000m,
            LinkedMoneyCare = true,
            MoneyCareLinkCode = "NVB-MC-1002",
            MoneyCareEmail = "binh.demo@example.com"
        };

        var kh3 = new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19001003",
            HolderName = "Lê Minh Cường",
            Email = "cuong.demo@example.com",
            Phone = "0909888777",
            Username = "cuong_demo",
            Password = "123456",
            Role = "Customer",
            Balance = 5_000_000m,
            AccountTier = "Standard",
            Status = "Active",
            CreatedAt = new DateTime(2026, 11, 6, 10, 13, 14),
            CardNumber = "4532886810035523",
            CardExpiry = "11/29",
            CardCvv = "205",
            DailyTransferLimit = 100_000_000m,
            LinkedMoneyCare = true,
            MoneyCareLinkCode = "NVB-MC-1003",
            MoneyCareEmail = "cuong.demo@example.com"
        };

        var kh4 = new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19001004",
            HolderName = "Trần Văn Bình",
            Email = "tranbinhprime@gmail.com",
            Phone = "0977221998",
            Username = "tranbinhprime",
            Password = "123456",
            Role = "Customer",
            Balance = 12_000_000m,
            AccountTier = "Platinum",
            Status = "Active",
            CreatedAt = new DateTime(2026, 11, 10, 11, 3, 8),
            CardNumber = "4532886810049905",
            CardExpiry = "12/30",
            CardCvv = "530",
            DailyTransferLimit = 500_000_000m,
            LinkedMoneyCare = false,
            MoneyCareLinkCode = "NVB-MC-1004"
        };

        var kh5 = new BankAccount
        {
            Id = _nextAccountId++,
            AccountNumber = "19001005",
            HolderName = "Phạm Thu Thảo",
            Email = "thuthao.pham@gmail.com",
            Phone = "0938112233",
            Username = "phamthao",
            Password = "123456",
            Role = "Customer",
            Balance = 6_400_000m,
            AccountTier = "Standard",
            Status = "Locked",
            CreatedAt = new DateTime(2026, 11, 15, 9, 0, 0),
            CardNumber = "4532886810058894",
            CardExpiry = "02/28",
            CardCvv = "612",
            CardFrozen = true,
            DailyTransferLimit = 50_000_000m,
            LinkedMoneyCare = false,
            MoneyCareLinkCode = "NVB-MC-1005"
        };

        _accounts.AddRange(new[] { kh1, kh2, kh3, kh4, kh5 });

        // MoneyCare Connections khớp 100% AccessToken bên MoneyCareDB.dbo.TaiKhoanBankSim
        _connections.AddRange(new[]
        {
            new MoneyCareConnection
            {
                Id = _nextConnId++,
                AccountNumber = kh1.AccountNumber,
                AccountHolder = kh1.HolderName,
                MoneyCareUserEmail = "an.demo@example.com",
                AccessToken = "tok_user1_998877",
                WebhookUrl = "http://localhost:5158/api/bank-webhook",
                Status = "Connected",
                AutoSyncEnabled = true,
                ConnectedAt = new DateTime(2026, 11, 30, 19, 2, 38),
                LastSyncedAt = new DateTime(2026, 11, 30, 19, 2, 38),
                SyncedTransactionCount = 1
            },
            new MoneyCareConnection
            {
                Id = _nextConnId++,
                AccountNumber = kh2.AccountNumber,
                AccountHolder = kh2.HolderName,
                MoneyCareUserEmail = "binh.demo@example.com",
                AccessToken = "tok_user2_665544",
                WebhookUrl = "http://localhost:5158/api/bank-webhook",
                Status = "Connected",
                AutoSyncEnabled = true,
                ConnectedAt = new DateTime(2026, 11, 30, 19, 2, 38),
                LastSyncedAt = new DateTime(2026, 11, 30, 19, 2, 38),
                SyncedTransactionCount = 1
            },
            new MoneyCareConnection
            {
                Id = _nextConnId++,
                AccountNumber = kh3.AccountNumber,
                AccountHolder = kh3.HolderName,
                MoneyCareUserEmail = "cuong.demo@example.com",
                AccessToken = "tok_user3_332211",
                WebhookUrl = "http://localhost:5158/api/bank-webhook",
                Status = "Connected",
                AutoSyncEnabled = true,
                ConnectedAt = new DateTime(2026, 11, 30, 19, 2, 38),
                LastSyncedAt = null,
                SyncedTransactionCount = 0
            }
        });

        // Rich Transaction History khớp BS_TXN_001, BS_TXN_002, BS_TXN_003 với MoneyCareDB
        void AddTx(string refCode, BankAccount acc, string cpAcc, string cpName, string cpBank, decimal amount,
            string dir, string type, string cat, string desc, DateTime date, string status = "Completed", bool synced = true)
        {
            _transactions.Add(new BankTransaction
            {
                Id = _nextTxId++,
                ReferenceCode = refCode,
                AccountNumber = acc.AccountNumber,
                AccountHolder = acc.HolderName,
                CounterpartyAccount = cpAcc,
                CounterpartyName = cpName,
                CounterpartyBank = cpBank,
                Amount = amount,
                Direction = dir,
                TransactionType = type,
                CategoryHint = cat,
                Description = desc,
                CreatedAt = date,
                Status = status,
                SyncedToMoneyCare = synced
            });
        }

        // 3 giao dịch khớp chính xác với MoneyCareDB.dbo.GiaoDichBankSim
        AddTx("BS_TXN_001", kh1, "001100998877", "Công ty TNHH Công nghệ ABC", "Vietcombank", 20_000_000m,
            "Income", "Salary", "Lương", "Nhan luong thang 11", new DateTime(2026, 11, 25, 19, 2, 38), "Completed", true);
        AddTx("BS_TXN_002", kh1, "FPT-TELECOM", "FPT Telecom", "Hóa đơn", 450_000m,
            "Expense", "Payment", "Internet", "Thanh toan tien internet", new DateTime(2026, 11, 30, 19, 2, 38), "Completed", false);
        AddTx("BS_TXN_003", kh2, "EVN-HCMC", "Điện lực EVN", "Hóa đơn", 1_200_000m,
            "Expense", "Payment", "Điện nước", "Thanh toan hoa don dien", new DateTime(2026, 11, 28, 19, 2, 38), "Completed", true);

        // Giao dịch bổ sung tháng 12/2026 cho Nguyễn Văn An (19001001)
        AddTx("BS_TXN_004", kh1, "QR-HIGHLANDS", "Highlands Coffee", "VNPay QR", 115_000m,
            "Expense", "Payment", "Ăn uống", "Cà phê sáng cùng nhóm", new DateTime(2026, 12, 3, 8, 45, 0), "Completed", false);
        AddTx("BS_TXN_005", kh1, "19001002", "Trần Thị Bình", "NovaBank", 350_000m,
            "Expense", "Transfer", "Ăn uống", "Chia tiền ăn trưa gia đình", new DateTime(2026, 12, 5, 12, 30, 0), "Completed", false);
        AddTx("BS_TXN_005", kh2, "19001001", "Nguyễn Văn An", "NovaBank", 350_000m,
            "Income", "Transfer", "Thu nhập khác", "Chia tiền ăn trưa gia đình", new DateTime(2026, 12, 5, 12, 30, 0), "Completed", false);
        AddTx("BS_TXN_006", kh1, "GRAB-VN", "Grab Vietnam", "Thẻ Visa", 180_000m,
            "Expense", "Payment", "Đi lại", "Di chuyển GrabCar đi làm", new DateTime(2026, 12, 6, 17, 20, 0), "Completed", false);

        // Giao dịch cho Lê Minh Cường (19001003), Trần Văn Bình (19001004), Phạm Thu Thảo (19001005)
        AddTx("BS_TXN_007", kh3, "0123456789", "Công ty Phần mềm XYZ", "MB Bank", 9_000_000m,
            "Income", "Salary", "Lương", "Nhận lương tháng 12", new DateTime(2026, 12, 1, 8, 30, 0), "Completed", false);
        AddTx("BS_TXN_008", kh4, "POS-WINMART", "Siêu thị WinMart+", "Thẻ Visa", 420_000m,
            "Expense", "Payment", "Ăn uống", "Mua thực phẩm cuối tuần", new DateTime(2026, 12, 4, 18, 10, 0), "Completed", false);
        AddTx("BS_TXN_009", kh4, "9988776655", "Sàn giao dịch quốc tế", "Ngân hàng ngoài", 55_000_000m,
            "Expense", "Transfer", "Chi tiêu khác", "Chuyển khoản giá trị cao chờ duyệt", new DateTime(2026, 12, 6, 22, 15, 0), "Flagged", false);
        AddTx("BS_TXN_010", kh5, "7766554433", "Tài khoản lạ 7766", "VPBank", 18_500_000m,
            "Expense", "Transfer", "Chi tiêu khác", "Giao dịch bất thường nửa đêm", new DateTime(2026, 12, 6, 2, 10, 0), "Flagged", false);
    }

    public BankAccount? Authenticate(string username, string password)
    {
        lock (_lock)
        {
            return _accounts.FirstOrDefault(a =>
                a.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) &&
                a.Password == password);
        }
    }

    public BankAccount? GetAccountById(int id)
    {
        lock (_lock) return _accounts.FirstOrDefault(a => a.Id == id);
    }

    public BankAccount? GetAccountByNumber(string accountNumber)
    {
        var normalized = accountNumber.Replace(" ", "").Trim();
        lock (_lock)
        {
            return _accounts.FirstOrDefault(a =>
                a.AccountNumber.Replace(" ", "").Equals(normalized, StringComparison.OrdinalIgnoreCase));
        }
    }

    public List<BankAccount> GetCustomerAccounts()
    {
        lock (_lock)
        {
            return _accounts.Where(a => a.Role == "Customer").OrderByDescending(a => a.CreatedAt).ToList();
        }
    }

    public (bool Success, string Message, BankAccount? Account) RegisterCustomer(
        string holderName, string email, string phone, string username, string password, string tier, decimal initialBalance = 5_000_000m)
    {
        lock (_lock)
        {
            if (_accounts.Any(a => a.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase)))
                return (false, "Tên đăng nhập đã tồn tại trong hệ thống.", null);

            if (_accounts.Any(a => a.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
                return (false, "Email này đã được đăng ký tài khoản NovaBank.", null);

            var id = _nextAccountId++;
            var random = new Random();
            var acc = new BankAccount
            {
                Id = id,
                AccountNumber = $"1900 8868 {id:D4}",
                HolderName = holderName.Trim(),
                Email = email.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? "0900 000 000" : phone.Trim(),
                Username = username.Trim(),
                Password = password,
                Role = "Customer",
                Balance = initialBalance,
                AccountTier = string.IsNullOrWhiteSpace(tier) ? "Standard" : tier,
                Status = "Active",
                CreatedAt = DateTime.Now,
                CardNumber = $"45328868{random.Next(1000, 9999)}{id:D4}",
                CardExpiry = $"{DateTime.Now.Month:D2}/{(DateTime.Now.Year + 4) % 100:D2}",
                CardCvv = random.Next(100, 999).ToString(),
                DailyTransferLimit = tier == "Platinum" ? 500_000_000m : tier == "Priority" ? 200_000_000m : 100_000_000m,
                MoneyCareLinkCode = $"NVB-MC-8868{id:D2}"
            };

            _accounts.Add(acc);

            if (initialBalance > 0)
            {
                _transactions.Add(new BankTransaction
                {
                    Id = _nextTxId++,
                    ReferenceCode = $"NVB{DateTime.Now:yyMMdd}{_nextTxId:D4}",
                    AccountNumber = acc.AccountNumber,
                    AccountHolder = acc.HolderName,
                    CounterpartyAccount = "NOVABANK-BONUS",
                    CounterpartyName = "NovaBank Welcome Gift",
                    CounterpartyBank = "NovaBank",
                    Amount = initialBalance,
                    Direction = "Income",
                    TransactionType = "Deposit",
                    CategoryHint = "Thưởng",
                    Description = "Số dư khởi tạo tài khoản mới NovaBank",
                    CreatedAt = DateTime.Now,
                    Status = "Completed",
                    SyncedToMoneyCare = false
                });
            }

            return (true, $"Mở tài khoản thành công! Số tài khoản của bạn là {acc.AccountNumber}.", acc);
        }
    }

    public UserDashboardViewModel GetUserDashboard(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId) ?? _accounts.First(a => a.Role == "Customer");
            var txs = _transactions
                .Where(t => t.AccountNumber == acc.AccountNumber)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();

            var now = DateTime.Now;
            var thisMonth = txs.Where(t => t.CreatedAt.Month == now.Month && t.CreatedAt.Year == now.Year && t.Status == "Completed").ToList();

            // 6-month chart data
            var labels = new List<string>();
            var incomeSeries = new List<decimal>();
            var expenseSeries = new List<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var dt = now.AddMonths(-i);
                labels.Add($"T{dt.Month}/{dt.Year % 100}");
                var monthTxs = txs.Where(t => t.CreatedAt.Month == dt.Month && t.CreatedAt.Year == dt.Year && t.Status == "Completed");
                var inc = monthTxs.Where(t => t.Direction == "Income").Sum(t => t.Amount);
                var exp = monthTxs.Where(t => t.Direction == "Expense").Sum(t => t.Amount);

                // Add subtle baseline mock values for older months without seed data so the chart always looks vivid
                if (i >= 3 && inc == 0 && exp == 0)
                {
                    inc = 24_000_000m + (i * 1_500_000m);
                    exp = 13_500_000m + (i * 900_000m);
                }

                incomeSeries.Add(inc);
                expenseSeries.Add(exp);
            }

            return new UserDashboardViewModel
            {
                Account = acc,
                RecentTransactions = txs.Take(7).ToList(),
                Connection = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber),
                MonthlyIncome = thisMonth.Where(t => t.Direction == "Income").Sum(t => t.Amount),
                MonthlyExpense = thisMonth.Where(t => t.Direction == "Expense").Sum(t => t.Amount),
                UnsyncedCount = txs.Count(t => !t.SyncedToMoneyCare && t.Status == "Completed"),
                ChartLabels = labels,
                ChartIncome = incomeSeries,
                ChartExpense = expenseSeries,
                QuickRecipients = _accounts.Where(a => a.Role == "Customer" && a.Id != acc.Id && a.Status == "Active").Take(4).ToList()
            };
        }
    }

    public List<BankTransaction> GetTransactionsForAccount(string accountNumber, string? search = null, string? direction = null, string? syncFilter = null)
    {
        lock (_lock)
        {
            var query = _transactions.Where(t => t.AccountNumber == accountNumber);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLowerInvariant();
                query = query.Where(t =>
                    t.Description.ToLowerInvariant().Contains(q) ||
                    t.CounterpartyName.ToLowerInvariant().Contains(q) ||
                    t.ReferenceCode.ToLowerInvariant().Contains(q) ||
                    t.CategoryHint.ToLowerInvariant().Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(direction) && direction != "All")
                query = query.Where(t => t.Direction == direction);

            if (syncFilter == "Synced")
                query = query.Where(t => t.SyncedToMoneyCare);
            else if (syncFilter == "Unsynced")
                query = query.Where(t => !t.SyncedToMoneyCare);

            return query.OrderByDescending(t => t.CreatedAt).ToList();
        }
    }

    public (bool Success, string Message) TransferMoney(int senderId, TransferViewModel model)
    {
        lock (_lock)
        {
            var sender = _accounts.FirstOrDefault(a => a.Id == senderId);
            if (sender == null) return (false, "Không tìm thấy tài khoản nguồn.");
            if (sender.Status != "Active") return (false, "Tài khoản của bạn đang bị khóa. Vui lòng liên hệ quản trị viên.");
            if (sender.CardFrozen) return (false, "Thẻ/Tài khoản đang ở chế độ tạm khóa bảo mật.");
            if (model.Amount <= 0) return (false, "Số tiền chuyển phải lớn hơn 0.");
            if (model.Amount > sender.Balance) return (false, "Số dư khả dụng không đủ để thực hiện giao dịch.");
            if (model.Amount > sender.DailyTransferLimit) return (false, $"Số tiền vượt quá hạn mức giao dịch trong ngày ({sender.DailyTransferLimit:N0} ₫).");

            var normalizedTarget = model.ToAccountNumber.Replace(" ", "").Trim();
            if (sender.AccountNumber.Replace(" ", "").Equals(normalizedTarget, StringComparison.OrdinalIgnoreCase))
                return (false, "Không thể tự chuyển tiền cho chính tài khoản của bạn.");

            // Flag unusually high transfers (>= 50M) for admin review demo
            var isFlagged = model.Amount >= 50_000_000m;
            var status = isFlagged ? "Flagged" : "Completed";

            sender.Balance -= model.Amount;

            var conn = _connections.FirstOrDefault(c => c.AccountNumber == sender.AccountNumber && c.Status == "Connected");
            var autoSynced = conn != null && conn.AutoSyncEnabled && !isFlagged;

            var txOut = new BankTransaction
            {
                Id = _nextTxId++,
                ReferenceCode = $"NVB{DateTime.Now:yyMMdd}{_nextTxId:D4}",
                AccountNumber = sender.AccountNumber,
                AccountHolder = sender.HolderName,
                CounterpartyAccount = model.ToAccountNumber.Trim(),
                CounterpartyName = model.RecipientName.Trim(),
                CounterpartyBank = string.IsNullOrWhiteSpace(model.BankName) ? "NovaBank" : model.BankName.Trim(),
                Amount = model.Amount,
                Direction = "Expense",
                TransactionType = "Transfer",
                CategoryHint = string.IsNullOrWhiteSpace(model.CategoryHint) ? "Chuyển khoản" : model.CategoryHint,
                Description = model.Description.Trim(),
                CreatedAt = DateTime.Now,
                Status = status,
                SyncedToMoneyCare = autoSynced
            };
            _transactions.Add(txOut);

            if (autoSynced && conn != null)
            {
                conn.LastSyncedAt = DateTime.Now;
                conn.SyncedTransactionCount++;
            }

            // If recipient is an internal NovaBank account, credit them too
            var recipient = _accounts.FirstOrDefault(a =>
                a.AccountNumber.Replace(" ", "").Equals(normalizedTarget, StringComparison.OrdinalIgnoreCase) &&
                a.Role == "Customer");

            if (recipient != null && !isFlagged)
            {
                recipient.Balance += model.Amount;
                var recConn = _connections.FirstOrDefault(c => c.AccountNumber == recipient.AccountNumber && c.Status == "Connected");
                var recSynced = recConn != null && recConn.AutoSyncEnabled;

                _transactions.Add(new BankTransaction
                {
                    Id = _nextTxId++,
                    ReferenceCode = txOut.ReferenceCode,
                    AccountNumber = recipient.AccountNumber,
                    AccountHolder = recipient.HolderName,
                    CounterpartyAccount = sender.AccountNumber,
                    CounterpartyName = sender.HolderName,
                    CounterpartyBank = "NovaBank",
                    Amount = model.Amount,
                    Direction = "Income",
                    TransactionType = "Transfer",
                    CategoryHint = "Chuyển khoản",
                    Description = model.Description.Trim(),
                    CreatedAt = DateTime.Now,
                    Status = "Completed",
                    SyncedToMoneyCare = recSynced
                });

                if (recSynced && recConn != null)
                {
                    recConn.LastSyncedAt = DateTime.Now;
                    recConn.SyncedTransactionCount++;
                }
            }

            if (isFlagged)
                return (true, $"Giao dịch {txOut.ReferenceCode} có giá trị lớn nên đang chờ Quản trị viên duyệt bảo mật.");

            return (true, $"Chuyển thành công {model.Amount:N0} ₫ đến {model.RecipientName}. Mã GD: {txOut.ReferenceCode}.");
        }
    }

    public (bool Success, string Message) DepositMoney(int accountId, DepositViewModel model)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            if (acc.Status != "Active") return (false, "Tài khoản đang bị khóa.");

            acc.Balance += model.Amount;
            var conn = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber && c.Status == "Connected");
            var autoSynced = conn != null && conn.AutoSyncEnabled;

            var tx = new BankTransaction
            {
                Id = _nextTxId++,
                ReferenceCode = $"NVB{DateTime.Now:yyMMdd}{_nextTxId:D4}",
                AccountNumber = acc.AccountNumber,
                AccountHolder = acc.HolderName,
                CounterpartyAccount = "EXT-DEPOSIT",
                CounterpartyName = string.IsNullOrWhiteSpace(model.Source) ? "Nguồn tiền ngoài" : model.Source.Trim(),
                CounterpartyBank = "Napas 247",
                Amount = model.Amount,
                Direction = "Income",
                TransactionType = "Deposit",
                CategoryHint = string.IsNullOrWhiteSpace(model.CategoryHint) ? "Lương" : model.CategoryHint,
                Description = string.IsNullOrWhiteSpace(model.Description) ? "Nhận tiền vào tài khoản" : model.Description.Trim(),
                CreatedAt = DateTime.Now,
                Status = "Completed",
                SyncedToMoneyCare = autoSynced
            };
            _transactions.Add(tx);

            if (autoSynced && conn != null)
            {
                conn.LastSyncedAt = DateTime.Now;
                conn.SyncedTransactionCount++;
            }

            return (true, $"Đã nhận +{model.Amount:N0} ₫ vào tài khoản. Mã GD: {tx.ReferenceCode}.");
        }
    }

    public (bool Success, string Message) ToggleCardFreeze(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            acc.CardFrozen = !acc.CardFrozen;
            return (true, acc.CardFrozen ? "Đã tạm khóa thẻ ảo NovaBank." : "Đã mở khóa thẻ ảo NovaBank.");
        }
    }

    public (bool Success, string Message) UpdateDailyLimit(int accountId, decimal newLimit)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            if (newLimit < 5_000_000m || newLimit > 500_000_000m)
                return (false, "Hạn mức ngày phải nằm trong khoảng 5,000,000 ₫ đến 500,000,000 ₫.");

            acc.DailyTransferLimit = newLimit;
            return (true, $"Đã cập nhật hạn mức chuyển khoản ngày thành {newLimit:N0} ₫.");
        }
    }

    // MoneyCare Open Banking Link operations
    public MoneyCareConnection? GetConnectionForAccount(string accountNumber)
    {
        lock (_lock) return _connections.FirstOrDefault(c => c.AccountNumber == accountNumber);
    }

    public (bool Success, string Message) ConnectMoneyCare(int accountId, string moneyCareEmail, string webhookUrl)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");

            var existing = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber);
            var token = $"nvb_live_mc_{Guid.NewGuid():N}"[..28];

            if (existing != null)
            {
                existing.MoneyCareUserEmail = moneyCareEmail.Trim();
                existing.WebhookUrl = string.IsNullOrWhiteSpace(webhookUrl) ? "http://localhost:5158/api/bank-webhook" : webhookUrl.Trim();
                existing.Status = "Connected";
                existing.AutoSyncEnabled = true;
                existing.AccessToken = token;
                existing.ConnectedAt = DateTime.Now;
            }
            else
            {
                _connections.Add(new MoneyCareConnection
                {
                    Id = _nextConnId++,
                    AccountNumber = acc.AccountNumber,
                    AccountHolder = acc.HolderName,
                    MoneyCareUserEmail = moneyCareEmail.Trim(),
                    AccessToken = token,
                    WebhookUrl = string.IsNullOrWhiteSpace(webhookUrl) ? "http://localhost:5158/api/bank-webhook" : webhookUrl.Trim(),
                    Status = "Connected",
                    AutoSyncEnabled = true,
                    ConnectedAt = DateTime.Now,
                    LastSyncedAt = DateTime.Now,
                    SyncedTransactionCount = 0
                });
            }

            acc.LinkedMoneyCare = true;
            acc.MoneyCareEmail = moneyCareEmail.Trim();
            return (true, "Liên kết tài khoản NovaBank với MoneyCare thành công! Mã kết nối Open Banking đã sẵn sàng.");
        }
    }

    public (bool Success, string Message) DisconnectMoneyCare(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");

            var conn = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber);
            if (conn != null)
            {
                conn.Status = "Revoked";
                conn.AutoSyncEnabled = false;
            }

            acc.LinkedMoneyCare = false;
            return (true, "Đã ngắt liên kết với MoneyCare.");
        }
    }

    public (bool Success, string Message) ToggleAutoSync(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            var conn = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber);
            if (conn == null || conn.Status == "Revoked") return (false, "Tài khoản chưa liên kết MoneyCare.");

            conn.AutoSyncEnabled = !conn.AutoSyncEnabled;
            conn.Status = conn.AutoSyncEnabled ? "Connected" : "Paused";
            return (true, conn.AutoSyncEnabled ? "Đã bật tự động đồng bộ giao dịch sang MoneyCare." : "Đã tạm dừng tự động đồng bộ.");
        }
    }

    public (bool Success, string Message) SyncTransactionsToMoneyCare(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            var conn = _connections.FirstOrDefault(c => c.AccountNumber == acc.AccountNumber && c.Status != "Revoked");
            if (conn == null) return (false, "Vui lòng liên kết tài khoản với MoneyCare trước khi đồng bộ.");

            var unsynced = _transactions
                .Where(t => t.AccountNumber == acc.AccountNumber && !t.SyncedToMoneyCare && t.Status == "Completed")
                .ToList();

            foreach (var tx in unsynced)
                tx.SyncedToMoneyCare = true;

            conn.LastSyncedAt = DateTime.Now;
            conn.SyncedTransactionCount += unsynced.Count;

            return unsynced.Count > 0
                ? (true, $"Đã đồng bộ thành công {unsynced.Count} giao dịch mới sang sổ thu chi MoneyCare!")
                : (true, "Tất cả giao dịch của bạn đã được đồng bộ với MoneyCare.");
        }
    }

    // ==================== ADMIN OPERATIONS ====================

    public AdminDashboardViewModel GetAdminDashboard()
    {
        lock (_lock)
        {
            var customers = _accounts.Where(a => a.Role == "Customer").ToList();
            var today = DateTime.Today;

            var labels = new List<string>();
            var volumes = new List<decimal>();
            for (int i = 6; i >= 0; i--)
            {
                var d = today.AddDays(-i);
                labels.Add(d.ToString("dd/MM"));
                var vol = _transactions.Where(t => t.CreatedAt.Date == d).Sum(t => t.Amount);
                // Baseline realistic system volume for earlier days
                if (vol == 0) vol = 18_000_000m + ((6 - i) * 7_500_000m);
                volumes.Add(vol);
            }

            return new AdminDashboardViewModel
            {
                TotalCustomers = customers.Count,
                ActiveCustomers = customers.Count(c => c.Status == "Active"),
                LockedCustomers = customers.Count(c => c.Status == "Locked"),
                TotalSystemBalance = customers.Sum(c => c.Balance),
                TotalTransactions = _transactions.Count,
                TodayVolume = _transactions.Where(t => t.CreatedAt.Date == today).Sum(t => t.Amount),
                FlaggedCount = _transactions.Count(t => t.Status == "Flagged"),
                LinkedMoneyCareCount = _connections.Count(c => c.Status == "Connected"),
                Accounts = customers.OrderByDescending(c => c.CreatedAt).ToList(),
                RecentTransactions = _transactions.OrderByDescending(t => t.CreatedAt).Take(10).ToList(),
                Connections = _connections.OrderByDescending(c => c.ConnectedAt).ToList(),
                VolumeLabels = labels,
                VolumeValues = volumes,
                TierLabels = new List<string> { "Standard", "Priority", "Platinum" },
                TierCounts = new List<int>
                {
                    customers.Count(c => c.AccountTier == "Standard"),
                    customers.Count(c => c.AccountTier == "Priority"),
                    customers.Count(c => c.AccountTier == "Platinum")
                }
            };
        }
    }

    public List<BankTransaction> GetAllTransactions(string? search = null, string? status = null, string? direction = null)
    {
        lock (_lock)
        {
            var query = _transactions.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLowerInvariant();
                query = query.Where(t =>
                    t.AccountHolder.ToLowerInvariant().Contains(q) ||
                    t.AccountNumber.ToLowerInvariant().Contains(q) ||
                    t.CounterpartyName.ToLowerInvariant().Contains(q) ||
                    t.ReferenceCode.ToLowerInvariant().Contains(q) ||
                    t.Description.ToLowerInvariant().Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
                query = query.Where(t => t.Status == status);

            if (!string.IsNullOrWhiteSpace(direction) && direction != "All")
                query = query.Where(t => t.Direction == direction);

            return query.OrderByDescending(t => t.CreatedAt).ToList();
        }
    }

    public List<MoneyCareConnection> GetAllConnections()
    {
        lock (_lock) return _connections.OrderByDescending(c => c.ConnectedAt).ToList();
    }

    public (bool Success, string Message) AdminToggleAccountLock(int accountId)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId && a.Role == "Customer");
            if (acc == null) return (false, "Không tìm thấy tài khoản khách hàng.");

            acc.Status = acc.Status == "Active" ? "Locked" : "Active";
            acc.CardFrozen = acc.Status == "Locked";
            return (true, acc.Status == "Locked"
                ? $"Đã khóa tài khoản {acc.AccountNumber} ({acc.HolderName})."
                : $"Đã mở khóa tài khoản {acc.AccountNumber} ({acc.HolderName}).");
        }
    }

    public (bool Success, string Message) AdminAdjustBalance(int accountId, decimal amount, string reason)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId && a.Role == "Customer");
            if (acc == null) return (false, "Không tìm thấy tài khoản.");
            if (amount == 0) return (false, "Số tiền điều chỉnh phải khác 0.");
            if (acc.Balance + amount < 0) return (false, "Số dư sau điều chỉnh không thể âm.");

            acc.Balance += amount;
            _transactions.Add(new BankTransaction
            {
                Id = _nextTxId++,
                ReferenceCode = $"ADM{DateTime.Now:yyMMdd}{_nextTxId:D4}",
                AccountNumber = acc.AccountNumber,
                AccountHolder = acc.HolderName,
                CounterpartyAccount = "NOVABANK-CORE",
                CounterpartyName = "Hệ thống NovaBank Admin",
                CounterpartyBank = "NovaBank",
                Amount = Math.Abs(amount),
                Direction = amount > 0 ? "Income" : "Expense",
                TransactionType = "Deposit",
                CategoryHint = amount > 0 ? "Nạp tiền" : "Điều chỉnh",
                Description = string.IsNullOrWhiteSpace(reason) ? "Điều chỉnh số dư bởi Quản trị viên" : reason.Trim(),
                CreatedAt = DateTime.Now,
                Status = "Completed",
                SyncedToMoneyCare = false
            });

            return (true, $"Đã {(amount > 0 ? "cộng" : "trừ")} {Math.Abs(amount):N0} ₫ cho tài khoản {acc.HolderName}.");
        }
    }

    public (bool Success, string Message) AdminUpdateTransactionStatus(int txId, string newStatus)
    {
        lock (_lock)
        {
            var tx = _transactions.FirstOrDefault(t => t.Id == txId);
            if (tx == null) return (false, "Không tìm thấy giao dịch.");

            var oldStatus = tx.Status;
            tx.Status = newStatus;

            // If rejecting a previously flagged outgoing transfer, refund sender
            if (oldStatus == "Flagged" && newStatus == "Rejected" && tx.Direction == "Expense")
            {
                var sender = _accounts.FirstOrDefault(a => a.AccountNumber == tx.AccountNumber);
                if (sender != null) sender.Balance += tx.Amount;
            }

            return (true, $"Đã cập nhật trạng thái giao dịch {tx.ReferenceCode} sang {newStatus}.");
        }
    }

    public (bool Success, string Message) AdminToggleConnectionStatus(int connId)
    {
        lock (_lock)
        {
            var conn = _connections.FirstOrDefault(c => c.Id == connId);
            if (conn == null) return (false, "Không tìm thấy kết nối Open Banking.");

            if (conn.Status == "Connected")
            {
                conn.Status = "Revoked";
                conn.AutoSyncEnabled = false;
            }
            else
            {
                conn.Status = "Connected";
                conn.AutoSyncEnabled = true;
            }

            var acc = _accounts.FirstOrDefault(a => a.AccountNumber == conn.AccountNumber);
            if (acc != null) acc.LinkedMoneyCare = conn.Status == "Connected";

            return (true, conn.Status == "Connected"
                ? $"Đã kích hoạt lại kết nối MoneyCare cho {conn.AccountHolder}."
                : $"Đã thu hồi quyền kết nối MoneyCare của {conn.AccountHolder}.");
        }
    }


public (bool Success, string Message) UpdateCustomerProfile(
    int accountId, string holderName, string email, string phone,
    DateTime? dateOfBirth = null, string gender = "", string address = "")
{
    lock (_lock)
    {
        var acc = _accounts.FirstOrDefault(a =>
            a.Id == accountId && a.Role == "Customer");

        if (acc == null)
            return (false, "Khong tim thay tai khoan.");

        if (string.IsNullOrWhiteSpace(holderName) ||
            string.IsNullOrWhiteSpace(email))
            return (false, "Ho ten va email khong duoc de trong.");

        if (_accounts.Any(a =>
            a.Id != accountId &&
            a.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
            return (false, "Email da duoc su dung.");

        acc.HolderName = holderName.Trim();
        acc.Email = email.Trim();
        acc.Phone = phone?.Trim() ?? "";
        acc.DateOfBirth = dateOfBirth;
        acc.Gender = gender?.Trim() ?? "";
        acc.Address = address?.Trim() ?? "";

        return (true, "Cap nhat thong tin ca nhan thanh cong.");
    }
}


public (bool Success, string Message) ChangeCustomerPassword(
    int accountId, string currentPassword, string newPassword)
{
    lock (_lock)
    {
        var acc = _accounts.FirstOrDefault(a =>
            a.Id == accountId && a.Role == "Customer");

        if (acc == null)
            return (false, "Khong tim thay tai khoan.");

        if (acc.Password != currentPassword)
            return (false, "Mat khau hien tai khong chinh xac.");

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            return (false, "Mat khau moi phai co it nhat 6 ky tu.");

        acc.Password = newPassword;

        return (true, "Doi mat khau thanh cong.");
    }
}
}
