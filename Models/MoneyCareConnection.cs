namespace NovaBank.Models;

public class MoneyCareConnection
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public string MoneyCareUserEmail { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = "http://localhost:5158/api/bank-webhook";

    /// <summary>
    /// "Connected", "Paused", "Revoked"
    /// </summary>
    public string Status { get; set; } = "Connected";

    public bool AutoSyncEnabled { get; set; } = true;
    public DateTime ConnectedAt { get; set; } = DateTime.Now;
    public DateTime? LastSyncedAt { get; set; }
    public int SyncedTransactionCount { get; set; }
}
