using GoVibe.Models;

namespace GoVibe.ViewModels;

public class MyTripsViewModel
{
    public List<JoinRequest> Upcoming { get; set; } = new();
    public List<JoinRequest> Completed { get; set; } = new();
    public List<JoinRequest> Pending { get; set; } = new();
    public List<JoinRequest> Rejected { get; set; } = new();
}