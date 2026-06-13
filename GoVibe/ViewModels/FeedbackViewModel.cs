using GoVibe.Models;
using System.ComponentModel.DataAnnotations;

namespace GoVibe.ViewModels;

public class FeedbackViewModel
{
    public int TripId { get; set; }
    public string TripTitle { get; set; } = string.Empty;

    public List<TripMember> OtherMembers { get; set; } = new();
    public bool AlreadyRatedTrip { get; set; }
}

// ── Đánh giá chuyến đi ────────────────────────────────────
public class RateTripViewModel
{
    public int TripId { get; set; }

    [Range(1, 5)]
    [Display(Name = "Mức độ vui")]
    public byte FunScore { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Mức độ an toàn")]
    public byte SafetyScore { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Đúng vibe")]
    public byte VibeScore { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Tổ chức tốt")]
    public byte OrganizationScore { get; set; } = 5;

    [Display(Name = "Muốn tham gia lần sau")]
    public bool WouldJoinAgain { get; set; } = true;

    [MaxLength(1000)]
    [Display(Name = "Nhận xét")]
    public string? Comment { get; set; }
}

// ── Đánh giá thành viên ───────────────────────────────────
public class RateMemberViewModel
{
    public int TripId { get; set; }
    public int ToUserId { get; set; }
    public string ToNickname { get; set; } = string.Empty;

    [Range(1, 5)]
    [Display(Name = "Đúng giờ")]
    public byte Punctuality { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Lịch sự")]
    public byte Politeness { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Thân thiện")]
    public byte Friendliness { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Tôn trọng")]
    public byte Respectfulness { get; set; } = 5;

    [Range(1, 5)]
    [Display(Name = "Hợp vibe")]
    public byte VibeMatch { get; set; } = 5;

    [MaxLength(500)]
    [Display(Name = "Nhận xét")]
    public string? Comment { get; set; }

    [Display(Name = "Không ghép lại với người này")]
    public bool DontMatchAgain { get; set; }
}