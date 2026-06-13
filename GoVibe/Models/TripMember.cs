using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class TripMember
{
    public int Id { get; set; }

    public int TripId { get; set; }
    public int UserId { get; set; }

    [Required, MaxLength(20)]
    public string CheckInStatus { get; set; } = "NotArrived";
    // NotArrived | Arrived | Late | Cancelled

    [Required, MaxLength(20)]
    public string RoleInTrip { get; set; } = "Member";
    // Host | Member

    public DateTime JoinedAt { get; set; } = DateTime.Now;

    // Navigation
    public Trip? Trip { get; set; }
    public User? User { get; set; }
}