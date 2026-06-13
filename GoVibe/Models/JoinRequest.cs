using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class JoinRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public int TripId { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";
    // Pending | Approved | Rejected | Cancelled

    [MaxLength(500)]
    public string? RequestMessage { get; set; }

    [MaxLength(500)]
    public string? RejectReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedBy { get; set; } // Admin UserId

    // Navigation
    public User? User { get; set; }
    public Trip? Trip { get; set; }
    public User? ApprovedByUser { get; set; }
}