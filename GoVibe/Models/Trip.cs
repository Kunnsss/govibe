using Microsoft.AspNetCore.Identity.Data;
using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class Trip
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Vibe { get; set; } = string.Empty;

    [Required]
    public DateOnly TripDate { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    [MaxLength(300)]
    public string? MeetingPoint { get; set; }

    [MaxLength(500)]
    public string? MeetingImage { get; set; }

    [MaxLength(50)]
    public string? BudgetRange { get; set; }

    public int MaxMembers { get; set; } = 10;
    public int CurrentMembers { get; set; } = 0;

    [MaxLength(50)]
    public string? VibeCode { get; set; }

    public string? SafetyRules { get; set; }

    [MaxLength(100)]
    public string? HostName { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Open";
    // Open | Full | Closed | Completed | Cancelled

    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public User? Creator { get; set; }
    public ICollection<JoinRequest> JoinRequests { get; set; } = new List<JoinRequest>();
    public ICollection<TripMember> TripMembers { get; set; } = new List<TripMember>();
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();

    // Helper
    public bool IsFull => CurrentMembers >= MaxMembers;
    public bool IsOpen => Status == "Open";
    public int SlotsLeft => MaxMembers - CurrentMembers;
}