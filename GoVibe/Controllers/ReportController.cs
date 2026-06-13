using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class ReportController : Controller
{
    private readonly GoVibeDbContext _db;

    public ReportController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /Report/Create?reportedUserId=5&tripId=3 ─────
    public async Task<IActionResult> Create(int reportedUserId, int? tripId)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Không cho tự report bản thân
        if (userId == reportedUserId)
        {
            TempData["Error"] = "Bạn không thể tự report bản thân.";
            return RedirectToAction("Index", "Trips");
        }

        var reportedUser = await _db.Users.FindAsync(reportedUserId);
        if (reportedUser == null) return NotFound();

        Trip? trip = null;
        if (tripId.HasValue)
            trip = await _db.Trips.FindAsync(tripId.Value);

        var vm = new ReportViewModel
        {
            ReportedUserId = reportedUserId,
            ReportedNickname = reportedUser.Nickname,
            TripId = tripId,
            TripTitle = trip?.Title
        };

        return View(vm);
    }

    // ── POST: /Report/Create ──────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReportViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid) return View(model);

        // Xử lý upload ảnh bằng chứng
        string? evidenceImagePath = null;
        if (model.EvidenceImageFile != null && model.EvidenceImageFile.Length > 0)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!allowedTypes.Contains(model.EvidenceImageFile.ContentType))
            {
                ModelState.AddModelError("EvidenceImageFile", "Chỉ chấp nhận file JPG, PNG, WEBP.");
                return View(model);
            }

            if (model.EvidenceImageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("EvidenceImageFile", "File không được vượt quá 5MB.");
                return View(model);
            }

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(),
                                             "wwwroot", "uploads", "reports");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.EvidenceImageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await model.EvidenceImageFile.CopyToAsync(stream);

            evidenceImagePath = $"/uploads/reports/{fileName}";
        }

        var report = new Report
        {
            TripId = model.TripId,
            ReporterId = userId.Value,
            ReportedUserId = model.ReportedUserId,
            Reason = model.Reason,
            Description = model.Description,
            EvidenceImage = evidenceImagePath,
            Status = "Pending"
        };

        _db.Reports.Add(report);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã gửi báo cáo. Chúng tôi sẽ xem xét sớm nhất có thể.";

        // Redirect về chuyến đi nếu có, không thì về danh sách
        if (model.TripId.HasValue)
            return RedirectToAction("Details", "Trips", new { id = model.TripId });

        return RedirectToAction("Index", "Trips");
    }

    // ── GET: /Report/MyReports ────────────────────────────
    public async Task<IActionResult> MyReports()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var reports = await _db.Reports
            .Include(r => r.ReportedUser)
            .Include(r => r.Trip)
            .Where(r => r.ReporterId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(reports);
    }
}