using System.ComponentModel.DataAnnotations;

namespace GoVibe.Models;

public class VibeProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    // Lưu dạng chuỗi phân cách bằng dấu phẩy, ví dụ: "Coffee,Hiking,Photography"
    public string? Interests { get; set; }

    // Ví dụ: "Chill,Food Tour,Photo Walk"
    public string? PreferredVibes { get; set; }

    [MaxLength(50)]
    public string? BudgetRange { get; set; } // "Under 200k" | "200k-500k" | "500k+"

    // Lưu ghi chú thời gian rảnh, ví dụ: "Cuối tuần buổi chiều"
    public string? Availability { get; set; }

    [MaxLength(20)]
    public string? GroupPreference { get; set; } // Group | 1-1 | Both

    [MaxLength(20)]
    public string? PersonalityType { get; set; } // Introvert | Ambivert | Extrovert

    public string? SafetyPreference { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation
    public User? User { get; set; }

    // Helper: trả về danh sách Interests dưới dạng List
    public List<string> GetInterestList() =>
        string.IsNullOrEmpty(Interests)
            ? new List<string>()
            : Interests.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

    public List<string> GetVibeList() =>
        string.IsNullOrEmpty(PreferredVibes)
            ? new List<string>()
            : PreferredVibes.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
}