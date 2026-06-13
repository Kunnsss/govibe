using System.ComponentModel.DataAnnotations;

namespace GoVibe.ViewModels;

public class VibeProfileViewModel
{
    [Display(Name = "Sở thích")]
    public List<string> SelectedInterests { get; set; } = new();

    [Display(Name = "Vibe yêu thích")]
    public List<string> SelectedVibes { get; set; } = new();

    [Display(Name = "Ngân sách")]
    public string? BudgetRange { get; set; }

    [Display(Name = "Thời gian rảnh")]
    public string? Availability { get; set; }

    [Display(Name = "Kiểu nhóm")]
    public string? GroupPreference { get; set; }

    [Display(Name = "Tính cách")]
    public string? PersonalityType { get; set; }

    [Display(Name = "Giới hạn an toàn")]
    public string? SafetyPreference { get; set; }

    [MaxLength(500)]
    [Display(Name = "Giới thiệu bản thân")]
    public string? Bio { get; set; }

    // Danh sách lựa chọn cố định
    public  List<string> AllInterests => new()
    {
        "Cà phê", "Ẩm thực", "Nhiếp ảnh", "Âm nhạc", "Du lịch",
        "Thể thao", "Đọc sách", "Gaming", "Nghệ thuật", "Phim ảnh"
    };

    public  List<string> AllVibes => new()
    {
        "Chill", "Food Tour", "Photo Walk", "Healing",
        "Adventure", "Culture", "Mystery Hangout"
    };
}