using GoVibe.Models;

namespace GoVibe.ViewModels;

public class TripDetailViewModel
{
    public Trip Trip { get; set; } = null!;
    public JoinRequest? MyRequest { get; set; }
    public bool ShowMeetingInfo { get; set; }
    public List<TripMember> Members { get; set; } = new();
    public TripMember? MyMember { get; set; } // thêm mới
}