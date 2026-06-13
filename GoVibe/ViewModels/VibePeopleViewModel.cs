using GoVibe.Models;

namespace GoVibe.ViewModels;

public class VibePeopleMatchViewModel
{
    public VibeProfile Profile { get; set; } = null!;
    public int Score { get; set; }
    public List<string> CommonInterests { get; set; } = new();
    public List<string> CommonVibes { get; set; } = new();
}

public class VibePeopleProfileViewModel
{
    public VibeProfile Profile { get; set; } = null!;
    public int Score { get; set; }
    public List<string> CommonInterests { get; set; } = new();
    public List<string> CommonVibes { get; set; } = new();
}