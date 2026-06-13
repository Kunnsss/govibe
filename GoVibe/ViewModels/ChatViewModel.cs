using GoVibe.Models;

namespace GoVibe.ViewModels;

public class ChatViewModel
{
    public User OtherUser { get; set; } = null!;
    public List<Message> Messages { get; set; } = new();
    public int Remaining { get; set; }
    public int TotalLimit { get; set; }
}