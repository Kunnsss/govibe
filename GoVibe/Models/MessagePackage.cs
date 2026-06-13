namespace GoVibe.Models;

public class MessagePackage
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExtraLimit { get; set; } = 100;
    public string? Note { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime RequestedAt { get; set; } = DateTime.Now;
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedBy { get; set; }

    public User? User { get; set; }
    public User? ApprovedByUser { get; set; }
}