using GoVibe.Data;
using GoVibe.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Hubs;

public class ChatHub : Hub
{
    private readonly GoVibeDbContext _db;

    public ChatHub(GoVibeDbContext db)
    {
        _db = db;
    }

    public async Task SendMessage(int receiverId, string content)
    {
        // Lấy senderId từ connection context
        var senderIdStr = Context.GetHttpContext()?.Session.GetString("UserId_str");
        if (!int.TryParse(senderIdStr, out int senderId)) return;

        // Kiểm tra giới hạn tin nhắn
        var (canSend, reason) = await CanSendMessage(senderId);
        if (!canSend)
        {
            await Clients.Caller.SendAsync("LimitReached", reason);
            return;
        }

        // Lưu tin nhắn
        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content.Trim(),
            SentAt = DateTime.Now
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        var sender = await _db.Users.FindAsync(senderId);

        // Gửi đến cả 2 phía
        var groupName = GetGroupName(senderId, receiverId);
        await Clients.Group(groupName).SendAsync("ReceiveMessage", new
        {
            id = message.Id,
            senderId = senderId,
            nickname = sender?.Nickname,
            content = message.Content,
            sentAt = message.SentAt.ToString("HH:mm")
        });
    }

    public async Task JoinConversation(int otherUserId)
    {
        var senderIdStr = Context.GetHttpContext()?.Session.GetString("UserId_str");
        if (!int.TryParse(senderIdStr, out int userId)) return;

        var groupName = GetGroupName(userId, otherUserId);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        // Đánh dấu tin nhắn đã đọc
        var unread = await _db.Messages
            .Where(m => m.SenderId == otherUserId
                     && m.ReceiverId == userId
                     && !m.IsRead)
            .ToListAsync();

        unread.ForEach(m => m.IsRead = true);
        await _db.SaveChangesAsync();
    }

    private async Task<(bool canSend, string reason)> CanSendMessage(int userId)
    {
        var setting = await _db.MessageSettings.FirstOrDefaultAsync()
                      ?? new MessageSetting();

        // Đếm tin nhắn đã gửi hôm nay
        DateTime from = setting.ResetType == "Daily"
            ? DateTime.Today
            : setting.ResetType == "Weekly"
                ? DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek)
                : DateTime.MinValue;

        int sentCount = await _db.Messages
            .CountAsync(m => m.SenderId == userId && m.SentAt >= from);

        // Cộng thêm gói đã được duyệt
        int extraLimit = await _db.MessagePackages
            .Where(p => p.UserId == userId && p.Status == "Approved")
            .SumAsync(p => (int?)p.ExtraLimit) ?? 0;

        int totalLimit = setting.FreeLimit + extraLimit;

        if (sentCount >= totalLimit)
            return (false, $"Bạn đã dùng hết {totalLimit} tin nhắn. Mua thêm gói để tiếp tục.");

        return (true, string.Empty);
    }

    private static string GetGroupName(int id1, int id2)
        => $"chat_{Math.Min(id1, id2)}_{Math.Max(id1, id2)}";
}