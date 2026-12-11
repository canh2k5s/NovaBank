using System.ComponentModel.DataAnnotations;

namespace NovaBank.Models;

public class BankAccount
{
    public int Id { get; set; }

    [Required]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    public string HolderName { get; set; } = string.Empty;

    public string AccountHolderName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;


    // Personal Information
    public DateTime? DateOfBirth { get; set; }

    public string Gender { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    // Mock identity information - demo only
    public string IdentityNumber { get; set; } = string.Empty;

    // "Unverified", "Pending", "Verified"
    public string KycStatus { get; set; } = "Unverified";

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// "Customer" or "Admin"
    /// </summary>
    public string Role { get; set; } = "Customer";

    public decimal Balance { get; set; }

    /// <summary>
    /// "Standard", "Priority", "Platinum"
    /// </summary>
    public string AccountTier { get; set; } = "Standard";

    /// <summary>
    /// "Active", "Locked", "Pending"
    /// </summary>
    public string Status { get; set; } = "Active";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Virtual Debit Card
    public string CardNumber { get; set; } = string.Empty;
    public string CardExpiry { get; set; } = "08/29";
    public string CardCvv { get; set; } = "842";
    public bool CardFrozen { get; set; }
    public decimal DailyTransferLimit { get; set; } = 100_000_000m;

    // MoneyCare Open Banking Link
    public int? MoneyCareUserId { get; set; }
    public bool LinkedMoneyCare { get; set; }
    public string MoneyCareLinkCode { get; set; } = string.Empty;
    public string? MoneyCareEmail { get; set; }

    public string MaskedCardNumber =>
        CardNumber.Length >= 4
            ? $"•••• •••• •••• {CardNumber[^4..]}"
            : "•••• •••• •••• ••••";

    public string FormattedCardNumber
    {
        get
        {
            var digits = CardNumber.Replace(" ", "");
            if (digits.Length != 16) return CardNumber;
            return $"{digits[..4]} {digits[4..8]} {digits[8..12]} {digits[12..]}";
        }
    }
}
