using GoVibe.Data;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class MessageController : Controller
{
    private readonly GoVibeDbContext _db;

    public MessageController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /Message/Chat/5 ──────────────────────────────
    public async Task<IActionResult> Chat(int userId)
    {
        int? myId = HttpContext.Session.GetInt32("UserId");
        if (myId == null) return RedirectToAction("Login", "Account");

        var otherUser = await _db.Users.FindAsync(userId);
        if (otherUser == null) return NotFound();

        // Lấy lịch sử tin nhắn
        var messages = await _db.Messages
            .Include(m => m.Sender)
            .Where(m => (m.SenderId == myId && m.ReceiverId == userId)
                     || (m.SenderId == userId && m.ReceiverId == myId))
            .OrderBy(m => m.SentAt)
            .ToListAsync();

        // Cài đặt giới hạn
        var setting = await _db.MessageSettings.FirstOrDefaultAsync() ?? new();
        DateTime from = setting.ResetType == "Daily" ? DateTime.Today : DateTime.MinValue;
        int sentCount = await _db.Messages
            .CountAsync(m => m.SenderId == myId && m.SentAt >= from);
        int extra = await _db.MessagePackages
            .Where(p => p.UserId == myId && p.Status == "Approved")
            .SumAsync(p => (int?)p.ExtraLimit) ?? 0;

        // Lưu UserId dạng string cho SignalR Hub
        HttpContext.Session.SetString("UserId_str", myId.ToString()!);

        var vm = new ChatViewModel
        {
            OtherUser = otherUser,
            Messages = messages,
            Remaining = Math.Max(0, setting.FreeLimit + extra - sentCount),
            TotalLimit = setting.FreeLimit + extra
        };

        return View(vm);
    }

    // ── GET: /Message/Inbox ───────────────────────────────────
    public async Task<IActionResult> Inbox()
    {
        int? myId = HttpContext.Session.GetInt32("UserId");
        if (myId == null) return RedirectToAction("Login", "Account");

        // Load tất cả tin nhắn liên quan đến user — về memory trước
        var allMessages = await _db.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == myId || m.ReceiverId == myId)
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        // Nhóm theo người kia — lấy tin nhắn mới nhất mỗi conversation
        var conversations = allMessages
            .GroupBy(m => m.SenderId == myId ? m.ReceiverId : m.SenderId)
            .Select(g => g.First()) // đã OrderByDescending SentAt nên First() là mới nhất
            .ToList();

        ViewBag.MyId = myId;
        return View(conversations);
    }
}