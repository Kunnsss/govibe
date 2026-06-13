using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class TripsController : Controller
{
    private readonly GoVibeDbContext _db;

    public TripsController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /Trips ───────────────────────────────────────
    public async Task<IActionResult> Index(string? vibe, string? city, string? budget)
    {
        var query = _db.Trips
            .Where(t => t.Status == "Open" || t.Status == "Full")
            .AsQueryable();

        if (!string.IsNullOrEmpty(vibe))
            query = query.Where(t => t.Vibe == vibe);

        if (!string.IsNullOrEmpty(city))
            query = query.Where(t => t.City.Contains(city));

        if (!string.IsNullOrEmpty(budget))
            query = query.Where(t => t.BudgetRange == budget);

        var trips = await query
            .OrderBy(t => t.TripDate)
            .ThenBy(t => t.StartTime)
            .ToListAsync();

        int? userId = HttpContext.Session.GetInt32("UserId");
        List<TripMatchViewModel> matched = new();

        if (userId != null)
        {
            var profile = await _db.VibeProfiles
                .FirstOrDefaultAsync(vp => vp.UserId == userId);

            if (profile != null)
                matched = MatchTrips(trips, profile);
        }

        ViewBag.SelectedVibe = vibe;
        ViewBag.SelectedCity = city;
        ViewBag.SelectedBudget = budget;
        ViewBag.AllVibes = new List<string>
        {
            "Chill", "Food Tour", "Photo Walk",
            "Healing", "Adventure", "Culture", "Mystery Hangout"
        };

        var vm = new TripsIndexViewModel
        {
            Trips = trips,
            Matched = matched
        };

        return View(vm);
    }

    // ── GET: /Trips/Details/5 ─────────────────────────────
    public async Task<IActionResult> Details(int id)
    {
        var trip = await _db.Trips
            .Include(t => t.Creator)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null) return NotFound();

        int? userId = HttpContext.Session.GetInt32("UserId");

        JoinRequest? myRequest = null;
        if (userId != null)
        {
            myRequest = await _db.JoinRequests
                .FirstOrDefaultAsync(jr => jr.TripId == id && jr.UserId == userId);
        }

        bool showMeetingInfo = myRequest?.Status == "Approved";
        bool isMember = showMeetingInfo;

        var members = isMember
            ? await _db.TripMembers
                .Include(tm => tm.User)
                .Where(tm => tm.TripId == id && tm.UserId != userId)
                .ToListAsync()
            : new List<TripMember>();

        TripMember? myMember = null;
        if (userId != null)
        {
            myMember = await _db.TripMembers
                .FirstOrDefaultAsync(tm => tm.TripId == id && tm.UserId == userId);
        }

        var vm = new TripDetailViewModel
        {
            Trip = trip,
            MyRequest = myRequest,
            ShowMeetingInfo = showMeetingInfo,
            Members = members,
            MyMember = myMember
        };

        return View(vm);
    }

    // ── POST: /Trips/Join ─────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int tripId, string? message)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var trip = await _db.Trips.FindAsync(tripId);
        if (trip == null || trip.Status != "Open")
        {
            TempData["Error"] = "Chuyến đi không còn nhận thêm người.";
            return RedirectToAction("Details", new { id = tripId });
        }

        // Lấy request cũ nếu có
        var existingRequest = await _db.JoinRequests
            .FirstOrDefaultAsync(jr => jr.TripId == tripId && jr.UserId == userId);

        if (existingRequest != null)
        {
            switch (existingRequest.Status)
            {
                case "Pending":
                    TempData["Error"] = "Bạn đã gửi yêu cầu, vui lòng chờ admin duyệt.";
                    return RedirectToAction("Details", new { id = tripId });

                case "Approved":
                    TempData["Error"] = "Bạn đã là thành viên của chuyến này rồi.";
                    return RedirectToAction("Details", new { id = tripId });

                case "Rejected":
                    TempData["Error"] = "Yêu cầu của bạn đã bị từ chối, không thể tham gia lại.";
                    return RedirectToAction("Details", new { id = tripId });

                case "Cancelled":
                    // Cho phép gửi lại — cập nhật request cũ
                    existingRequest.Status = "Pending";
                    existingRequest.RequestMessage = message;
                    existingRequest.CreatedAt = DateTime.Now;
                    existingRequest.ApprovedAt = null;
                    existingRequest.ApprovedBy = null;
                    existingRequest.RejectReason = null;

                    await _db.SaveChangesAsync();

                    TempData["Success"] = "Đã gửi lại yêu cầu tham gia! Vui lòng chờ admin duyệt.";
                    return RedirectToAction("Details", new { id = tripId });
            }
        }

        // Chưa có request nào → tạo mới
        var request = new JoinRequest
        {
            UserId = userId.Value,
            TripId = tripId,
            RequestMessage = message,
            Status = "Pending"
        };

        _db.JoinRequests.Add(request);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã gửi yêu cầu tham gia! Vui lòng chờ admin duyệt.";
        return RedirectToAction("Details", new { id = tripId });
    }

    // ── POST: /Trips/CancelJoin ───────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelJoin(int requestId)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var request = await _db.JoinRequests
            .FirstOrDefaultAsync(jr => jr.Id == requestId && jr.UserId == userId);

        if (request == null || request.Status != "Pending")
        {
            TempData["Error"] = "Không thể hủy yêu cầu này.";
            return RedirectToAction("Details", new { id = request?.TripId });
        }

        request.Status = "Cancelled";
        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã hủy yêu cầu tham gia.";

        // Nếu đang ở MyTrips thì redirect về MyTrips, không thì về Details
        string? referer = Request.Headers["Referer"].ToString();
        if (!string.IsNullOrEmpty(referer) && referer.Contains("MyTrips"))
            return RedirectToAction("MyTrips");

        return RedirectToAction("Details", new { id = request.TripId });
    }

    // ── POST: /Trips/CheckIn ──────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int tripId)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var member = await _db.TripMembers
            .FirstOrDefaultAsync(tm => tm.TripId == tripId && tm.UserId == userId);

        if (member == null)
        {
            TempData["Error"] = "Bạn không phải thành viên của chuyến này.";
            return RedirectToAction("Details", new { id = tripId });
        }

        if (member.CheckInStatus == "Arrived")
        {
            TempData["Error"] = "Bạn đã check-in rồi.";
            return RedirectToAction("Details", new { id = tripId });
        }

        member.CheckInStatus = "Arrived";
        await _db.SaveChangesAsync();

        TempData["Success"] = "Check-in thành công! Chúc vui vẻ 🎉";
        return RedirectToAction("Details", new { id = tripId });
    }

    // ── GET: /Trips/MyTrips ───────────────────────────────
    public async Task<IActionResult> MyTrips()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var requests = await _db.JoinRequests
            .Include(jr => jr.Trip)
            .Where(jr => jr.UserId == userId)
            .OrderByDescending(jr => jr.CreatedAt)
            .ToListAsync();

        var vm = new MyTripsViewModel
        {
            Upcoming = requests.Where(r =>
                r.Status == "Approved" &&
                r.Trip!.Status != "Completed" &&
                r.Trip!.Status != "Cancelled").ToList(),

            Completed = requests.Where(r =>
                r.Status == "Approved" &&
                r.Trip!.Status == "Completed").ToList(),

            Pending = requests.Where(r =>
                r.Status == "Pending").ToList(),

            Rejected = requests.Where(r =>
                r.Status == "Rejected" ||
                r.Status == "Cancelled").ToList()
        };

        return View(vm);
    }

    // ── Matching algorithm ────────────────────────────────
    private static List<TripMatchViewModel> MatchTrips(List<Trip> trips, VibeProfile profile)
    {
        var result = new List<TripMatchViewModel>();
        var userVibes = profile.GetVibeList();
        var userBudget = profile.BudgetRange;
        var userGroup = profile.GroupPreference;

        foreach (var trip in trips)
        {
            int score = 0;
            var reasons = new List<string>();
            bool vibeMatch = userVibes.Contains(trip.Vibe);
            bool groupMatch = false;

            // ── Kiểu nhóm (30đ) — ngang tầm quan trọng với vibe ──
            if (userGroup == "Both")
            {
                score += 10;
                // Không thêm reason vì không ưu tiên gì cụ thể
            }
            else if (userGroup == "1-1" && trip.MaxMembers <= 2)
            {
                score += 30;
                groupMatch = true;
                reasons.Add("Đúng kiểu 1-1");
            }
            else if (userGroup == "Group" && trip.MaxMembers > 2)
            {
                score += 30;
                groupMatch = true;
                reasons.Add("Đúng kiểu nhóm");
            }

            // ── Vibe (30đ) ─────────────────────────────────────────
            if (vibeMatch)
            {
                score += 30;
                reasons.Add("Cùng vibe");
            }

            // ── Ngân sách (20đ) ────────────────────────────────────
            if (!string.IsNullOrEmpty(userBudget) && trip.BudgetRange == userBudget)
            {
                score += 20;
                reasons.Add("Phù hợp ngân sách");
            }

            // ── Bonus: cả vibe lẫn nhóm đều khớp (+20đ bonus) ─────
            if (vibeMatch && groupMatch)
            {
                score += 20;
                reasons.Add("Hoàn toàn hợp vibe");
            }

            // Chỉ gợi ý nếu có ít nhất 1 tiêu chí khớp
            if (score > 0)
            {
                result.Add(new TripMatchViewModel
                {
                    Trip = trip,
                    Score = Math.Min(score, 100), // cap tối đa 100đ
                    Reasons = reasons
                });
            }
        }

        return result
            .OrderByDescending(r => r.Score)
            .ToList();
    }
}