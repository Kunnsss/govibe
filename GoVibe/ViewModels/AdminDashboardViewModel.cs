using GoVibe.Models;

namespace GoVibe.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalTrips { get; set; }
    public int OpenTrips { get; set; }
    public int PendingRequests { get; set; }
    public int PendingReports { get; set; }

    public List<Trip> RecentTrips { get; set; } = new();
    public List<JoinRequest> RecentRequests { get; set; } = new();
}