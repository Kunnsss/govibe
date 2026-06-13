using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class VibePeopleController : Controller
{
    private readonly GoVibeDbContext _db;

    public VibePeopleController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /VibePeople ──────────────────────────────────
    public async Task<IActionResult> Index()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Kiểm tra consent
        var consent = await _db.VibeMatchConsents
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (consent == null || !consent.Consented)
            return View("Consent");

        return RedirectToAction("Discover");
    }

    // ── POST: /VibePeople/SetConsent ──────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetConsent(bool agree)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var consent = await _db.VibeMatchConsents
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (consent == null)
        {
            consent = new VibeMatchConsent { UserId = userId.Value };
            _db.VibeMatchConsents.Add(consent);
        }

        consent.Consented = agree;
        consent.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();

        if (!agree)
            return RedirectToAction("Index", "Home");

        return RedirectToAction("Discover");
    }

    // ── GET: /VibePeople/Discover ─────────────────────────
    public async Task<IActionResult> Discover()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Xác nhận consent
        var consent = await _db.VibeMatchConsents
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Consented);
        if (consent == null) return RedirectToAction("Index");

        // Profile của mình
        var myProfile = await _db.VibeProfiles
            .Include(vp => vp.User)
            .FirstOrDefaultAsync(vp => vp.UserId == userId);

        if (myProfile == null)
        {
            TempData["Error"] = "Bạn cần tạo Vibe Profile trước.";
            return RedirectToAction("CreateProfile", "VibeProfile");
        }

        // Lấy tất cả user đã consent + có profile (trừ mình)
        var others = await _db.VibeProfiles
            .Include(vp => vp.User)
            .Where(vp => vp.UserId != userId
                      && vp.User!.Status == "Active"
                      && _db.VibeMatchConsents.Any(c => c.UserId == vp.UserId && c.Consented))
            .ToListAsync();

        // Block list
        var blocked = await _db.BlockMatches
            .Where(bm => bm.UserId == userId || bm.BlockedId == userId)
            .Select(bm => bm.UserId == userId ? bm.BlockedId : bm.UserId)
            .ToListAsync();

        others = others.Where(o => !blocked.Contains(o.UserId)).ToList();

        // Tính điểm match
        var matched = others
            .Select(o => new VibePeopleMatchViewModel
            {
                Profile = o,
                Score = CalcMatchScore(myProfile, o),
                CommonInterests = GetCommon(myProfile.GetInterestList(), o.GetInterestList()),
                CommonVibes = GetCommon(myProfile.GetVibeList(), o.GetVibeList())
            })
            .Where(m => m.Score > 0)
            .OrderByDescending(m => m.Score)
            .ToList();

        // Đếm tin nhắn còn lại
        var setting = await _db.MessageSettings.FirstOrDefaultAsync() ?? new MessageSetting();
        DateTime from = setting.ResetType == "Daily" ? DateTime.Today : DateTime.MinValue;
        int sentToday = await _db.Messages
            .CountAsync(m => m.SenderId == userId && m.SentAt >= from);
        int extraLimit = await _db.MessagePackages
            .Where(p => p.UserId == userId && p.Status == "Approved")
            .SumAsync(p => (int?)p.ExtraLimit) ?? 0;
        int remaining = Math.Max(0, setting.FreeLimit + extraLimit - sentToday);

        ViewBag.Remaining = remaining;
        ViewBag.FreeLimit = setting.FreeLimit + extraLimit;
        ViewBag.HasPending = await _db.MessagePackages
            .AnyAsync(p => p.UserId == userId && p.Status == "Pending");

        return View(matched);
    }

    // ── GET: /VibePeople/Profile/5 ────────────────────────
    public async Task<IActionResult> Profile(int id)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var consent = await _db.VibeMatchConsents
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Consented);
        if (consent == null) return RedirectToAction("Index");

        var profile = await _db.VibeProfiles
            .Include(vp => vp.User)
            .FirstOrDefaultAsync(vp => vp.UserId == id);

        if (profile == null || profile.User?.Status != "Active")
            return NotFound();

        // Kiểm tra consent của người kia
        var otherConsent = await _db.VibeMatchConsents
            .FirstOrDefaultAsync(c => c.UserId == id && c.Consented);
        if (otherConsent == null) return NotFound();

        // Tính điểm chung
        var myProfile = await _db.VibeProfiles
            .FirstOrDefaultAsync(vp => vp.UserId == userId);

        var vm = new VibePeopleProfileViewModel
        {
            Profile = profile,
            Score = myProfile != null ? CalcMatchScore(myProfile, profile) : 0,
            CommonInterests = myProfile != null
                ? GetCommon(myProfile.GetInterestList(), profile.GetInterestList())
                : new List<string>(),
            CommonVibes = myProfile != null
                ? GetCommon(myProfile.GetVibeList(), profile.GetVibeList())
                : new List<string>()
        };

        return View(vm);
    }


    // ── GET: /VibePeople/ConfirmBuyPackage ────────────────────
    public async Task<IActionResult> ConfirmBuyPackage()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        bool hasPending = await _db.MessagePackages
            .AnyAsync(p => p.UserId == userId && p.Status == "Pending");

        if (hasPending)
        {
            TempData["Error"] = "Bạn đã có yêu cầu đang chờ duyệt.";
            return RedirectToAction("Discover");
        }

        // Load setting từ DB
        var setting = await _db.MessageSettings.FirstOrDefaultAsync()
                      ?? new MessageSetting();

        return View(setting);
    }
    // ── POST: /VibePeople/BuyPackage ──────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyPackage()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Kiểm tra đã có pending chưa
        bool hasPending = await _db.MessagePackages
            .AnyAsync(p => p.UserId == userId && p.Status == "Pending");

        if (hasPending)
        {
            TempData["Error"] = "Bạn đã có yêu cầu đang chờ duyệt.";
            return RedirectToAction("Discover");
        }

        _db.MessagePackages.Add(new MessagePackage
        {
            UserId = userId.Value,
            ExtraLimit = 100,
            Status = "Pending"
        });

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã gửi yêu cầu mua gói! Chờ admin duyệt.";
        return RedirectToAction("Discover");
    }

    // ── Helpers ───────────────────────────────────────────
    private static int CalcMatchScore(VibeProfile a, VibeProfile b)
    {
        int score = 0;

        var commonInterests = GetCommon(a.GetInterestList(), b.GetInterestList());
        var commonVibes = GetCommon(a.GetVibeList(), b.GetVibeList());

        score += commonInterests.Count * 15; // mỗi sở thích chung +15đ
        score += commonVibes.Count * 20; // mỗi vibe chung +20đ

        // Cùng thành phố +10đ
        if (!string.IsNullOrEmpty(a.User?.City)
         && a.User.City == b.User?.City)
            score += 10;

        return Math.Min(score, 100);
    }

    private static List<string> GetCommon(List<string> a, List<string> b)
        => a.Intersect(b, StringComparer.OrdinalIgnoreCase).ToList();
}