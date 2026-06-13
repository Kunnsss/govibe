using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GoVibe.ViewModels;

public class ReportViewModel
{
    public int ReportedUserId { get; set; }
    public string ReportedNickname { get; set; } = string.Empty;

    public int? TripId { get; set; }
    public string? TripTitle { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn lý do.")]
    [Display(Name = "Lý do")]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(2000)]
    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Display(Name = "Ảnh bằng chứng")]
    public IFormFile? EvidenceImageFile { get; set; }

    public static List<string> AllReasons => new()
    {
        "Inappropriate",
        "Harassment",
        "Fraud",
        "WrongInfo",
        "NoShow",
        "Other"
    };

    public static Dictionary<string, string> ReasonLabels => new()
    {
        { "Inappropriate", "Hành vi không phù hợp" },
        { "Harassment",    "Quấy rối"               },
        { "Fraud",         "Lừa đảo"                },
        { "WrongInfo",     "Thông tin sai"           },
        { "NoShow",        "Không đến điểm hẹn"     },
        { "Other",         "Lý do khác"             }
    };
}