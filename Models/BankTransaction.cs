namespace NovaBank.Models;

public class BankTransaction
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public string CounterpartyAccount { get; set; } = string.Empty;
    public string CounterpartyName { get; set; } = string.Empty;
    public string CounterpartyBank { get; set; } = "NovaBank";
    public decimal Amount { get; set; }

    /// <summary>
    /// "Income" (Tiền vào) or "Expense" (Tiền ra)
    /// </summary>
    public string Direction { get; set; } = "Expense";

    /// <summary>
    /// "Transfer", "Deposit", "Payment", "Salary"
    /// </summary>
    public string TransactionType { get; set; } = "Transfer";

    /// <summary>
    /// Category suggestion for MoneyCare auto-sync (e.g. Ăn uống, Lương, Mua sắm, Hóa đơn)
    /// </summary>
    public string CategoryHint { get; set; } = "Khác";

    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// "Completed", "Pending", "Flagged", "Rejected"
    /// </summary>
    public string Status { get; set; } = "Completed";

    public bool SyncedToMoneyCare { get; set; }
}
