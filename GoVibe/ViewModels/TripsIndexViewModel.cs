using GoVibe.Models;

namespace GoVibe.ViewModels;

public class TripsIndexViewModel
{
    public List<Trip> Trips { get; set; } = new();
    public List<TripMatchViewModel> Matched { get; set; } = new();
}

public class TripMatchViewModel
{
    public Trip Trip { get; set; } = null!;
    public int Score { get; set; }
    public List<string> Reasons { get; set; } = new(); // lý do phù hợp
}