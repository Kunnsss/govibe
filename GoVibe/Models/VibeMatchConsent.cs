namespace GoVibe.Models;

public class VibeMatchConsent
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public bool Consented { get; set; } = false;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public User? User { get; set; }
}