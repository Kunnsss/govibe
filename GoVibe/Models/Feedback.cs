using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class Feedback
{
    public int Id { get; set; }

    public int TripId { get; set; }
    public int FromUserId { get; set; }
    public int? ToUserId { get; set; } // null = đánh giá chuyến đi, có giá trị = đánh giá thành viên

    [Required, MaxLength(20)]
    public string Type { get; set; } = "Trip"; // Trip | Member

    // Đánh giá chuyến đi
    public byte? FunScore { get; set; }          // 1-5
    public byte? SafetyScore { get; set; }        // 1-5
    public byte? VibeScore { get; set; }          // 1-5
    public byte? OrganizationScore { get; set; }  // 1-5
    public bool? WouldJoinAgain { get; set; }

    // Đánh giá thành viên
    public byte? Punctuality { get; set; }   // 1-5
    public byte? Politeness { get; set; }    // 1-5
    public byte? Friendliness { get; set; }  // 1-5
    public byte? Respectfulness { get; set; }// 1-5
    public byte? VibeMatch { get; set; }     // 1-5

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public Trip? Trip { get; set; }
    public User? FromUser { get; set; }
    public User? ToUser { get; set; }
}