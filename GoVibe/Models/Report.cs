using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class Report
{
    public int Id { get; set; }

    public int? TripId { get; set; }
    public int ReporterId { get; set; }
    public int ReportedUserId { get; set; }

    [Required, MaxLength(100)]
    public string Reason { get; set; } = string.Empty;
    // Inappropriate | Harassment | Fraud | WrongInfo | NoShow | Other

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? EvidenceImage { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";
    // Pending | Reviewing | Resolved | Rejected

    [MaxLength(1000)]
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public Trip? Trip { get; set; }
    public User? Reporter { get; set; }
    public User? ReportedUser { get; set; }
}