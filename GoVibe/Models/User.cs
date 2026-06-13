using Microsoft.AspNetCore.Identity.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoVibe.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Nickname { get; set; } = string.Empty;

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Password { get; set; } = string.Empty; // lưu hash

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    [NotMapped]
    public int? Age => DateOfBirth.HasValue
        ? (int)((DateTime.Today - DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.25)
        : null;

    [MaxLength(20)]
    public string? Gender { get; set; } // Male | Female | Non-binary | Other

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Avatar { get; set; }

    [Required, MaxLength(20)]
    public string Role { get; set; } = "User"; // Guest | User | Admin

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Active"; // Active | Locked | Deleted

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public VibeProfile? VibeProfile { get; set; }
    public ICollection<JoinRequest> JoinRequests { get; set; } = new List<JoinRequest>();
    public ICollection<TripMember> TripMembers { get; set; } = new List<TripMember>();
    public ICollection<Trip> CreatedTrips { get; set; } = new List<Trip>();
    public ICollection<Report> SentReports { get; set; } = new List<Report>();
    public ICollection<BlockMatch> BlockedUsers { get; set; } = new List<BlockMatch>();

   
}