using System.ComponentModel.DataAnnotations.Schema;

namespace GoVibe.Models;

public class MessageSetting
{
    public int Id { get; set; }
    public int FreeLimit { get; set; } = 20;
    public string ResetType { get; set; } = "Daily";
    public string? BankName { get; set; }
    public string? BankAccount { get; set; }
    public string? BankOwner { get; set; }
    public int PackagePrice { get; set; } = 20000;
    public int PackageAmount { get; set; } = 100;
    public string? QrCodeImage { get; set; } // URL ảnh QR
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [Column("UpdatedBy")]
    public int? UpdatedBy { get; set; }

    [ForeignKey("UpdatedBy")]
    public User? UpdatedByUser { get; set; }
}