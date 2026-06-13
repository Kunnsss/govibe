using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class FeedbackController : Controller
{
    private readonly GoVibeDbContext _db;

    public FeedbackController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /Feedback/Rate/5 (tripId) ────────────────────
    public async Task<IActionResult> Rate(int tripId)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var trip = await _db.Trips.FindAsync(tripId);
        if (trip == null) return NotFound();

        // Chỉ member đã tham gia mới được đánh giá
        bool isMember = await _db.TripMembers
            .AnyAsync(tm => tm.TripId == tripId && tm.UserId == userId);

        if (!isMember)
        {
            TempData["Error"] = "Bạn không phải thành viên của chuyến này.";
            return RedirectToAction("Details", "Trips", new { id = tripId });
        }

        // Lấy danh sách thành viên khác trong chuyến
        var members = await _db.TripMembers
            .Include(tm => tm.User)
            .Where(tm => tm.TripId == tripId && tm.UserId != userId)
            .ToListAsync();

        // Kiểm tra đã đánh giá chuyến chưa
        bool ratedTrip = await _db.Feedbacks
            .AnyAsync(f => f.TripId == tripId
                        && f.FromUserId == userId
                        && f.Type == "Trip");

        var vm = new FeedbackViewModel
        {
            TripId = tripId,
            TripTitle = trip.Title,
            OtherMembers = members,
            AlreadyRatedTrip = ratedTrip
        };

        return View(vm);
    }

    // ── POST: /Feedback/RateTrip ──────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RateTrip(RateTripViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Kiểm tra đã đánh giá chưa
        bool already = await _db.Feedbacks
            .AnyAsync(f => f.TripId == model.TripId
                        && f.FromUserId == userId
                        && f.Type == "Trip");

        if (!already)
        {
            var feedback = new Feedback
            {
                TripId = model.TripId,
                FromUserId = userId.Value,
                ToUserId = null,
                Type = "Trip",
                FunScore = model.FunScore,
                SafetyScore = model.SafetyScore,
                VibeScore = model.VibeScore,
                OrganizationScore = model.OrganizationScore,
                WouldJoinAgain = model.WouldJoinAgain,
                Comment = model.Comment
            };

            _db.Feedbacks.Add(feedback);
            await _db.SaveChangesAsync();
        }

        TempData["Success"] = "Đã đánh giá chuyến đi!";
        return RedirectToAction("Rate", new { tripId = model.TripId });
    }

    // ── POST: /Feedback/RateMember ────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RateMember(RateMemberViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Kiểm tra đã đánh giá người này trong chuyến chưa
        bool already = await _db.Feedbacks
            .AnyAsync(f => f.TripId == model.TripId
                        && f.FromUserId == userId
                        && f.ToUserId == model.ToUserId
                        && f.Type == "Member");

        if (!already)
        {
            var feedback = new Feedback
            {
                TripId = model.TripId,
                FromUserId = userId.Value,
                ToUserId = model.ToUserId,
                Type = "Member",
                Punctuality = model.Punctuality,
                Politeness = model.Politeness,
                Friendliness = model.Friendliness,
                Respectfulness = model.Respectfulness,
                VibeMatch = model.VibeMatch,
                Comment = model.Comment
            };

            _db.Feedbacks.Add(feedback);
        }

        // Xử lý Don't match again
        if (model.DontMatchAgain)
        {
            bool blockExists = await _db.BlockMatches
                .AnyAsync(bm => bm.UserId == userId && bm.BlockedId == model.ToUserId);

            if (!blockExists)
            {
                _db.BlockMatches.Add(new BlockMatch
                {
                    UserId = userId.Value,
                    BlockedId = model.ToUserId
                });
            }
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã đánh giá thành viên!";
        return RedirectToAction("Rate", new { tripId = model.TripId });
    }
}