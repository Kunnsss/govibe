using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class Message
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }

    [Required, MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;
    public DateTime SentAt { get; set; } = DateTime.Now;

    public User? Sender { get; set; }
    public User? Receiver { get; set; }
}