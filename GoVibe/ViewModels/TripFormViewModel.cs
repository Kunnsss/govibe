using System.ComponentModel.DataAnnotations;

namespace GoVibe.ViewModels;

public class TripFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên chuyến.")]
    [MaxLength(200)]
    [Display(Name = "Tên chuyến")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập thành phố.")]
    [Display(Name = "Thành phố")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vibe.")]
    [Display(Name = "Vibe")]
    public string Vibe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày.")]
    [Display(Name = "Ngày")]
    public DateOnly TripDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));

    [Required(ErrorMessage = "Vui lòng chọn giờ bắt đầu.")]
    [Display(Name = "Giờ bắt đầu")]
    public TimeOnly StartTime { get; set; } = new TimeOnly(15, 0);

    [Display(Name = "Giờ kết thúc")]
    public TimeOnly? EndTime { get; set; }

    [Display(Name = "Điểm hẹn")]
    public string? MeetingPoint { get; set; }

    [Display(Name = "Ngân sách")]
    public string? BudgetRange { get; set; }

    [Range(2, 50)]
    [Display(Name = "Số thành viên tối đa")]
    public int MaxMembers { get; set; } = 6;

    [Display(Name = "Vibe Code")]
    public string? VibeCode { get; set; }

    [Display(Name = "Quy tắc an toàn")]
    public string? SafetyRules { get; set; } =
        "Chỉ gặp ở nơi công cộng. Tôn trọng mọi người. Có quyền rời chuyến bất cứ lúc nào.";

    [Display(Name = "Host")]
    public string? HostName { get; set; }

    [Display(Name = "Trạng thái")]
    public string Status { get; set; } = "Open";

    public static List<string> AllVibes => new()
    {
        "Chill", "Food Tour", "Photo Walk",
        "Healing", "Adventure", "Culture", "Mystery Hangout"
    };

    public static List<string> AllStatuses => new()
    {
        "Open", "Full", "Closed", "Completed", "Cancelled"
    };
}