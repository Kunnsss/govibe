namespace GoVibe.Models;

public class BlockMatch
{
    public int Id { get; set; }
    public int UserId { get; set; }    // người chọn block
    public int BlockedId { get; set; } // người bị block khỏi matching

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public User? User { get; set; }
    public User? BlockedUser { get; set; }
}