using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class AdminController : Controller
{
    private readonly GoVibeDbContext _db;

    public AdminController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── Kiểm tra quyền Admin ──────────────────────────────
    private bool IsAdmin() =>
        HttpContext.Session.GetString("Role") == "Admin";

    private IActionResult DenyIfNotAdmin() =>
        RedirectToAction("AccessDenied", "Account");

    // ════════════════════════════════════════════════════════
    // DASHBOARD
    // ════════════════════════════════════════════════════════

    // ── GET: /Admin ───────────────────────────────────────
    public async Task<IActionResult> Index()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var vm = new AdminDashboardViewModel
        {
            TotalUsers = await _db.Users.CountAsync(u => u.Role == "User"),
            TotalTrips = await _db.Trips.CountAsync(),
            OpenTrips = await _db.Trips.CountAsync(t => t.Status == "Open"),
            PendingRequests = await _db.JoinRequests.CountAsync(jr => jr.Status == "Pending"),
            PendingReports = await _db.Reports.CountAsync(r => r.Status == "Pending"),
            RecentTrips = await _db.Trips
                                    .OrderByDescending(t => t.CreatedAt)
                                    .Take(5)
                                    .ToListAsync(),
            RecentRequests = await _db.JoinRequests
                                    .Include(jr => jr.User)
                                    .Include(jr => jr.Trip)
                                    .Where(jr => jr.Status == "Pending")
                                    .OrderByDescending(jr => jr.CreatedAt)
                                    .Take(5)
                                    .ToListAsync()
        };

        return View(vm);
    }

    // ════════════════════════════════════════════════════════
    // MANAGE TRIPS
    // ════════════════════════════════════════════════════════

    // ── GET: /Admin/Trips ─────────────────────────────────
    public async Task<IActionResult> Trips()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var trips = await _db.Trips
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(trips);
    }

    // ── GET: /Admin/CreateTrip ────────────────────────────
    public IActionResult CreateTrip()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();
        return View(new TripFormViewModel());
    }

    // ── POST: /Admin/CreateTrip ───────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTrip(TripFormViewModel model)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();
        if (!ModelState.IsValid) return View(model);

        int adminId = HttpContext.Session.GetInt32("UserId")!.Value;

        var trip = new Trip
        {
            Title = model.Title,
            Description = model.Description,
            City = model.City,
            Vibe = model.Vibe,
            TripDate = model.TripDate,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            MeetingPoint = model.MeetingPoint,
            BudgetRange = model.BudgetRange,
            MaxMembers = model.MaxMembers,
            VibeCode = model.VibeCode ?? GenerateVibeCode(),
            SafetyRules = model.SafetyRules,
            HostName = model.HostName,
            Status = "Open",
            CreatedBy = adminId
        };

        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã tạo chuyến \"{trip.Title}\" thành công!";
        return RedirectToAction("Trips");
    }

    // ── GET: /Admin/EditTrip/5 ────────────────────────────
    public async Task<IActionResult> EditTrip(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        var model = new TripFormViewModel
        {
            Id = trip.Id,
            Title = trip.Title,
            Description = trip.Description,
            City = trip.City,
            Vibe = trip.Vibe,
            TripDate = trip.TripDate,
            StartTime = trip.StartTime,
            EndTime = trip.EndTime,
            MeetingPoint = trip.MeetingPoint,
            BudgetRange = trip.BudgetRange,
            MaxMembers = trip.MaxMembers,
            VibeCode = trip.VibeCode,
            SafetyRules = trip.SafetyRules,
            HostName = trip.HostName,
            Status = trip.Status
        };

        return View(model);
    }

    // ── POST: /Admin/EditTrip/5 ───────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTrip(TripFormViewModel model)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();
        if (!ModelState.IsValid) return View(model);

        var trip = await _db.Trips.FindAsync(model.Id);
        if (trip == null) return NotFound();

        trip.Title = model.Title;
        trip.Description = model.Description;
        trip.City = model.City;
        trip.Vibe = model.Vibe;
        trip.TripDate = model.TripDate;
        trip.StartTime = model.StartTime;
        trip.EndTime = model.EndTime;
        trip.MeetingPoint = model.MeetingPoint;
        trip.BudgetRange = model.BudgetRange;
        trip.MaxMembers = model.MaxMembers;
        trip.VibeCode = model.VibeCode;
        trip.SafetyRules = model.SafetyRules;
        trip.HostName = model.HostName;
        trip.Status = model.Status;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật chuyến đi!";
        return RedirectToAction("Trips");
    }

    // ── POST: /Admin/DeleteTrip ───────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTrip(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        _db.Trips.Remove(trip);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã xóa chuyến đi.";
        return RedirectToAction("Trips");
    }

    // ── POST: /Admin/UpdateTripStatus ─────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTripStatus(int id, string status)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var trip = await _db.Trips.FindAsync(id);
        if (trip == null) return NotFound();

        trip.Status = status;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Đã đổi trạng thái thành \"{status}\".";
        return RedirectToAction("Trips");
    }

    // ════════════════════════════════════════════════════════
    // APPROVE JOIN REQUESTS
    // ════════════════════════════════════════════════════════

    // ── GET: /Admin/Requests ──────────────────────────────
    public async Task<IActionResult> Requests(int? tripId)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var query = _db.JoinRequests
            .Include(jr => jr.User)
            .Include(jr => jr.Trip)
            .AsQueryable();

        if (tripId.HasValue)
            query = query.Where(jr => jr.TripId == tripId);

        var requests = await query
            .OrderByDescending(jr => jr.CreatedAt)
            .ToListAsync();

        ViewBag.TripId = tripId;
        ViewBag.Trips = await _db.Trips
            .Where(t => t.Status == "Open" || t.Status == "Full")
            .OrderByDescending(t => t.TripDate)
            .ToListAsync();

        return View(requests);
    }

    // ── POST: /Admin/ApproveRequest ───────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRequest(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        int adminId = HttpContext.Session.GetInt32("UserId")!.Value;

        var request = await _db.JoinRequests
            .Include(jr => jr.Trip)
            .FirstOrDefaultAsync(jr => jr.Id == id);

        if (request == null) return NotFound();

        request.Status = "Approved";
        request.ApprovedAt = DateTime.Now;
        request.ApprovedBy = adminId;

        // Tạo TripMember
        bool alreadyMember = await _db.TripMembers
            .AnyAsync(tm => tm.TripId == request.TripId && tm.UserId == request.UserId);

        if (!alreadyMember)
        {
            _db.TripMembers.Add(new TripMember
            {
                TripId = request.TripId,
                UserId = request.UserId,
                RoleInTrip = "Member",
                CheckInStatus = "NotArrived"
            });

            // Cập nhật số thành viên
            if (request.Trip != null)
            {
                request.Trip.CurrentMembers++;
                if (request.Trip.CurrentMembers >= request.Trip.MaxMembers)
                    request.Trip.Status = "Full";
            }
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã duyệt yêu cầu tham gia!";
        return RedirectToAction("Requests");
    }

    // ── POST: /Admin/RejectRequest ────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectRequest(int id, string? reason)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var request = await _db.JoinRequests.FindAsync(id);
        if (request == null) return NotFound();

        request.Status = "Rejected";
        request.RejectReason = reason;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã từ chối yêu cầu.";
        return RedirectToAction("Requests");
    }

    // ════════════════════════════════════════════════════════
    // MANAGE USERS
    // ════════════════════════════════════════════════════════

    // ── GET: /Admin/Users ─────────────────────────────────
    public async Task<IActionResult> Users()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var users = await _db.Users
            .Where(u => u.Role != "Admin")
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return View(users);
    }

    // ── POST: /Admin/ToggleLockUser ───────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLockUser(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Status = user.Status == "Active" ? "Locked" : "Active";
        await _db.SaveChangesAsync();

        TempData["Success"] = user.Status == "Locked"
            ? $"Đã khóa tài khoản {user.Nickname}."
            : $"Đã mở khóa tài khoản {user.Nickname}.";

        return RedirectToAction("Users");
    }

    // ════════════════════════════════════════════════════════
    // MANAGE REPORTS
    // ════════════════════════════════════════════════════════

    // ── GET: /Admin/Reports ───────────────────────────────
    public async Task<IActionResult> Reports()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var reports = await _db.Reports
            .Include(r => r.Reporter)
            .Include(r => r.ReportedUser)
            .Include(r => r.Trip)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(reports);
    }

    // ── POST: /Admin/UpdateReportStatus ──────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateReportStatus(int id, string status, string? note)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var report = await _db.Reports.FindAsync(id);
        if (report == null) return NotFound();

        report.Status = status;
        report.AdminNote = note;
        report.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật trạng thái report.";
        return RedirectToAction("Reports");
    }

    // ════════════════════════════════════════════════════════
    // HELPER
    // ════════════════════════════════════════════════════════

    private static string GenerateVibeCode()
    {
        var colors = new[] { "BLUE", "GREEN", "RED", "GOLD", "PINK", "SILVER" };
        var animals = new[] { "FOX", "WOLF", "BEAR", "EAGLE", "TIGER", "PANDA" };
        var rng = new Random();
        return $"{colors[rng.Next(colors.Length)]} {animals[rng.Next(animals.Length)]}";
    }



    // ── GET: /Admin/MessageSettings ───────────────────────────
    public async Task<IActionResult> MessageSettings()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var setting = await _db.MessageSettings.FirstOrDefaultAsync()
                       ?? new MessageSetting();
        var packages = await _db.MessagePackages
            .Include(p => p.User)
            .OrderByDescending(p => p.RequestedAt)
            .ToListAsync();

        ViewBag.Packages = packages;
        return View(setting);
    }

    // ── POST: /Admin/UpdateMessageSettings ────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMessageSettings(
    int freeLimit, string resetType,
    string? bankName, string? bankAccount, string? bankOwner,
    int packagePrice, int packageAmount,
    IFormFile? qrCodeFile)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var setting = await _db.MessageSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            setting = new MessageSetting();
            _db.MessageSettings.Add(setting);
        }

        setting.FreeLimit = freeLimit;
        setting.ResetType = resetType;
        setting.BankName = bankName;
        setting.BankAccount = bankAccount;
        setting.BankOwner = bankOwner;
        setting.PackagePrice = packagePrice;
        setting.PackageAmount = packageAmount;
        setting.UpdatedAt = DateTime.Now;
        setting.UpdatedBy = HttpContext.Session.GetInt32("UserId");

        // Xử lý upload ảnh QR
        if (qrCodeFile != null && qrCodeFile.Length > 0)
        {
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!allowedTypes.Contains(qrCodeFile.ContentType))
            {
                TempData["Error"] = "Chỉ chấp nhận file JPG, PNG, WEBP.";
                return RedirectToAction("MessageSettings");
            }

            if (qrCodeFile.Length > 2 * 1024 * 1024)
            {
                TempData["Error"] = "File không được vượt quá 2MB.";
                return RedirectToAction("MessageSettings");
            }

            // Xóa ảnh cũ nếu có
            if (!string.IsNullOrEmpty(setting.QrCodeImage))
            {
                var oldPath = Path.Combine(
                    Directory.GetCurrentDirectory(), "wwwroot",
                    setting.QrCodeImage.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            // Lưu ảnh mới
            var uploadFolder = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "uploads", "qr");
            Directory.CreateDirectory(uploadFolder);

            var fileName = $"qr_{Guid.NewGuid()}{Path.GetExtension(qrCodeFile.FileName)}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await qrCodeFile.CopyToAsync(stream);

            setting.QrCodeImage = $"/uploads/qr/{fileName}";
        }

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật cài đặt!";
        return RedirectToAction("MessageSettings");
    }

    // ── POST: /Admin/ApprovePackage ───────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApprovePackage(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var pkg = await _db.MessagePackages.FindAsync(id);
        if (pkg == null) return NotFound();

        pkg.Status = "Approved";
        pkg.ApprovedAt = DateTime.Now;
        pkg.ApprovedBy = HttpContext.Session.GetInt32("UserId");

        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã duyệt gói tin nhắn!";
        return RedirectToAction("MessageSettings");
    }

    // ── POST: /Admin/RejectPackage ────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectPackage(int id)
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        var pkg = await _db.MessagePackages.FindAsync(id);
        if (pkg == null) return NotFound();

        pkg.Status = "Rejected";
        await _db.SaveChangesAsync();

        TempData["Success"] = "Đã từ chối gói.";
        return RedirectToAction("MessageSettings");
    }

    // ── GET: /Admin/ExportExcel ───────────────────────────────
    public async Task<IActionResult> ExportExcel()
    {
        if (!IsAdmin()) return DenyIfNotAdmin();

        // Load toàn bộ data
        var users = await _db.Users
            .Where(u => u.Role != "Admin")
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        var trips = await _db.Trips
            .Include(t => t.Creator)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var requests = await _db.JoinRequests
            .Include(jr => jr.User)
            .Include(jr => jr.Trip)
            .OrderByDescending(jr => jr.CreatedAt)
            .ToListAsync();

        var reports = await _db.Reports
            .Include(r => r.Reporter)
            .Include(r => r.ReportedUser)
            .Include(r => r.Trip)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var feedbacks = await _db.Feedbacks
            .Include(f => f.FromUser)
            .Include(f => f.ToUser)
            .Include(f => f.Trip)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        var messages = await _db.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        var packages = await _db.MessagePackages
            .Include(p => p.User)
            .OrderByDescending(p => p.RequestedAt)
            .ToListAsync();

        using var wb = new ClosedXML.Excel.XLWorkbook();

        // ── Style chung ───────────────────────────────────────
        var headerFill = ClosedXML.Excel.XLColor.FromHtml("#7C3AED");
        var headerFont = ClosedXML.Excel.XLColor.White;
        var altFill = ClosedXML.Excel.XLColor.FromHtml("#F5F3FF");
        var borderColor = ClosedXML.Excel.XLColor.FromHtml("#E9E3FF");

        void StyleHeader(ClosedXML.Excel.IXLRow row, int colCount)
        {
            var range = row.Worksheet.Range(row.RowNumber(), 1, row.RowNumber(), colCount);
            range.Style.Fill.BackgroundColor = headerFill;
            range.Style.Font.FontColor = headerFont;
            range.Style.Font.Bold = true;
            range.Style.Font.FontName = "Arial";
            range.Style.Font.FontSize = 11;
            range.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
            range.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
            range.Style.Border.OutsideBorderColor = borderColor;
        }

        void StyleData(ClosedXML.Excel.IXLWorksheet ws, int startRow, int endRow, int colCount)
        {
            for (int r = startRow; r <= endRow; r++)
            {
                var range = ws.Range(r, 1, r, colCount);
                range.Style.Font.FontName = "Arial";
                range.Style.Font.FontSize = 10;
                if (r % 2 == 0)
                    range.Style.Fill.BackgroundColor = altFill;
                range.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                range.Style.Border.OutsideBorderColor = borderColor;
            }
        }

        // ══════════════════════════════════════════════════════
        // Sheet 1 — Tổng quan
        // ══════════════════════════════════════════════════════
        var wsSum = wb.Worksheets.Add("Tổng quan");
        wsSum.Cell("A1").Value = "GoVibe — Báo cáo tổng quan hệ thống";
        wsSum.Cell("A1").Style.Font.Bold = true;
        wsSum.Cell("A1").Style.Font.FontSize = 16;
        wsSum.Cell("A1").Style.Font.FontName = "Arial";
        wsSum.Cell("A1").Style.Font.FontColor = ClosedXML.Excel.XLColor.FromHtml("#7C3AED");

        wsSum.Cell("A2").Value = $"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}";
        wsSum.Cell("A2").Style.Font.FontColor = ClosedXML.Excel.XLColor.Gray;
        wsSum.Cell("A2").Style.Font.FontSize = 10;

        var summaryData = new[]
        {
        new[] { "Chỉ số",                   "Số lượng"                                              },
        new[] { "Tổng người dùng",           users.Count.ToString()                                  },
        new[] { "Người dùng Active",         users.Count(u => u.Status == "Active").ToString()       },
        new[] { "Người dùng bị khóa",        users.Count(u => u.Status == "Locked").ToString()       },
        new[] { "Tổng chuyến đi",            trips.Count.ToString()                                  },
        new[] { "Chuyến đang mở",            trips.Count(t => t.Status == "Open").ToString()         },
        new[] { "Chuyến hoàn thành",         trips.Count(t => t.Status == "Completed").ToString()    },
        new[] { "Tổng yêu cầu tham gia",     requests.Count.ToString()                               },
        new[] { "Yêu cầu được duyệt",        requests.Count(r => r.Status == "Approved").ToString()  },
        new[] { "Yêu cầu đang chờ",         requests.Count(r => r.Status == "Pending").ToString()   },
        new[] { "Tổng báo cáo",             reports.Count.ToString()                                },
        new[] { "Báo cáo chưa xử lý",       reports.Count(r => r.Status == "Pending").ToString()    },
        new[] { "Tổng đánh giá",            feedbacks.Count.ToString()                              },
        new[] { "Tổng tin nhắn",            messages.Count.ToString()                               },
        new[] { "Yêu cầu mua gói",          packages.Count.ToString()                               },
        new[] { "Gói chờ duyệt",            packages.Count(p => p.Status == "Pending").ToString()   },
    };

        int sumRow = 4;
        foreach (var row in summaryData)
        {
            wsSum.Cell(sumRow, 1).Value = row[0];
            wsSum.Cell(sumRow, 2).Value = row[1];
            if (sumRow == 4) StyleHeader(wsSum.Row(sumRow), 2);
            sumRow++;
        }

        StyleData(wsSum, 5, sumRow - 1, 2);
        wsSum.Column(1).Width = 30;
        wsSum.Column(2).Width = 15;

        // ══════════════════════════════════════════════════════
        // Sheet 2 — Người dùng
        // ══════════════════════════════════════════════════════
        var wsUsers = wb.Worksheets.Add("Người dùng");
        var userHeaders = new[]
        {
        "ID", "Họ tên", "Nickname", "Email",
        "Số điện thoại", "Thành phố", "Giới tính",
        "Ngày sinh", "Trạng thái", "Ngày tạo"
    };

        for (int c = 0; c < userHeaders.Length; c++)
            wsUsers.Cell(1, c + 1).Value = userHeaders[c];
        StyleHeader(wsUsers.Row(1), userHeaders.Length);

        for (int i = 0; i < users.Count; i++)
        {
            var u = users[i];
            int r = i + 2;
            wsUsers.Cell(r, 1).Value = u.Id;
            wsUsers.Cell(r, 2).Value = u.FullName;
            wsUsers.Cell(r, 3).Value = u.Nickname;
            wsUsers.Cell(r, 4).Value = u.Email;
            wsUsers.Cell(r, 5).Value = u.Phone;
            wsUsers.Cell(r, 6).Value = u.City;
            wsUsers.Cell(r, 7).Value = u.Gender ?? "—";
            wsUsers.Cell(r, 8).Value = u.DateOfBirth?.ToString("dd/MM/yyyy") ?? "—";
            wsUsers.Cell(r, 9).Value = u.Status;
            wsUsers.Cell(r, 10).Value = u.CreatedAt.ToString("dd/MM/yyyy HH:mm");
        }

        StyleData(wsUsers, 2, users.Count + 1, userHeaders.Length);
        wsUsers.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 3 — Chuyến đi
        // ══════════════════════════════════════════════════════
        var wsTrips = wb.Worksheets.Add("Chuyến đi");
        var tripHeaders = new[]
        {
        "ID", "Tên chuyến", "Vibe", "Thành phố",
        "Ngày", "Giờ bắt đầu", "Ngân sách",
        "Tối đa", "Hiện tại", "Vibe Code",
        "Trạng thái", "Tạo bởi", "Ngày tạo"
    };

        for (int c = 0; c < tripHeaders.Length; c++)
            wsTrips.Cell(1, c + 1).Value = tripHeaders[c];
        StyleHeader(wsTrips.Row(1), tripHeaders.Length);

        for (int i = 0; i < trips.Count; i++)
        {
            var t = trips[i];
            int r = i + 2;
            wsTrips.Cell(r, 1).Value = t.Id;
            wsTrips.Cell(r, 2).Value = t.Title;
            wsTrips.Cell(r, 3).Value = t.Vibe;
            wsTrips.Cell(r, 4).Value = t.City;
            wsTrips.Cell(r, 5).Value = t.TripDate.ToString("dd/MM/yyyy");
            wsTrips.Cell(r, 6).Value = t.StartTime.ToString("HH:mm");
            wsTrips.Cell(r, 7).Value = t.BudgetRange ?? "—";
            wsTrips.Cell(r, 8).Value = t.MaxMembers;
            wsTrips.Cell(r, 9).Value = t.CurrentMembers;
            wsTrips.Cell(r, 10).Value = t.VibeCode ?? "—";
            wsTrips.Cell(r, 11).Value = t.Status;
            wsTrips.Cell(r, 12).Value = t.Creator?.Nickname ?? "—";
            wsTrips.Cell(r, 13).Value = t.CreatedAt.ToString("dd/MM/yyyy HH:mm");
        }

        StyleData(wsTrips, 2, trips.Count + 1, tripHeaders.Length);
        wsTrips.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 4 — Yêu cầu tham gia
        // ══════════════════════════════════════════════════════
        var wsReq = wb.Worksheets.Add("Yêu cầu tham gia");
        var reqHeaders = new[]
        {
        "ID", "Người dùng", "Email", "Chuyến đi",
        "Lời nhắn", "Trạng thái", "Lý do từ chối",
        "Ngày gửi", "Ngày duyệt"
    };

        for (int c = 0; c < reqHeaders.Length; c++)
            wsReq.Cell(1, c + 1).Value = reqHeaders[c];
        StyleHeader(wsReq.Row(1), reqHeaders.Length);

        for (int i = 0; i < requests.Count; i++)
        {
            var req = requests[i];
            int r = i + 2;
            wsReq.Cell(r, 1).Value = req.Id;
            wsReq.Cell(r, 2).Value = req.User?.Nickname ?? "—";
            wsReq.Cell(r, 3).Value = req.User?.Email ?? "—";
            wsReq.Cell(r, 4).Value = req.Trip?.Title ?? "—";
            wsReq.Cell(r, 5).Value = req.RequestMessage ?? "—";
            wsReq.Cell(r, 6).Value = req.Status;
            wsReq.Cell(r, 7).Value = req.RejectReason ?? "—";
            wsReq.Cell(r, 8).Value = req.CreatedAt.ToString("dd/MM/yyyy HH:mm");
            wsReq.Cell(r, 9).Value = req.ApprovedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—";
        }

        StyleData(wsReq, 2, requests.Count + 1, reqHeaders.Length);
        wsReq.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 5 — Đánh giá
        // ══════════════════════════════════════════════════════
        var wsFb = wb.Worksheets.Add("Đánh giá");
        var fbHeaders = new[]
        {
        "ID", "Loại", "Chuyến đi", "Người đánh giá",
        "Người được đánh giá", "Vui", "An toàn", "Vibe",
        "Tổ chức", "Muốn đi lại", "Nhận xét", "Ngày"
    };

        for (int c = 0; c < fbHeaders.Length; c++)
            wsFb.Cell(1, c + 1).Value = fbHeaders[c];
        StyleHeader(wsFb.Row(1), fbHeaders.Length);

        for (int i = 0; i < feedbacks.Count; i++)
        {
            var f = feedbacks[i];
            int r = i + 2;
            wsFb.Cell(r, 1).Value = f.Id;
            wsFb.Cell(r, 2).Value = f.Type;
            wsFb.Cell(r, 3).Value = f.Trip?.Title ?? "—";
            wsFb.Cell(r, 4).Value = f.FromUser?.Nickname ?? "—";
            wsFb.Cell(r, 5).Value = f.ToUser?.Nickname ?? "—";
            wsFb.Cell(r, 6).Value = f.FunScore?.ToString() ?? "—";
            wsFb.Cell(r, 7).Value = f.SafetyScore?.ToString() ?? "—";
            wsFb.Cell(r, 8).Value = f.VibeScore?.ToString() ?? "—";
            wsFb.Cell(r, 9).Value = f.OrganizationScore?.ToString() ?? "—";
            wsFb.Cell(r, 10).Value = f.WouldJoinAgain.HasValue
                ? (f.WouldJoinAgain.Value ? "Có" : "Không") : "—";
            wsFb.Cell(r, 11).Value = f.Comment ?? "—";
            wsFb.Cell(r, 12).Value = f.CreatedAt.ToString("dd/MM/yyyy HH:mm");
        }

        StyleData(wsFb, 2, feedbacks.Count + 1, fbHeaders.Length);
        wsFb.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 6 — Báo cáo vi phạm
        // ══════════════════════════════════════════════════════
        var wsRep = wb.Worksheets.Add("Báo cáo vi phạm");
        var repHeaders = new[]
        {
        "ID", "Người báo cáo", "Người bị báo cáo",
        "Chuyến đi", "Lý do", "Mô tả",
        "Trạng thái", "Ghi chú admin", "Ngày gửi"
    };

        for (int c = 0; c < repHeaders.Length; c++)
            wsRep.Cell(1, c + 1).Value = repHeaders[c];
        StyleHeader(wsRep.Row(1), repHeaders.Length);

        for (int i = 0; i < reports.Count; i++)
        {
            var rep = reports[i];
            int r = i + 2;
            wsRep.Cell(r, 1).Value = rep.Id;
            wsRep.Cell(r, 2).Value = rep.Reporter?.Nickname ?? "—";
            wsRep.Cell(r, 3).Value = rep.ReportedUser?.Nickname ?? "—";
            wsRep.Cell(r, 4).Value = rep.Trip?.Title ?? "—";
            wsRep.Cell(r, 5).Value = ReportViewModel.ReasonLabels
                .GetValueOrDefault(rep.Reason, rep.Reason);
            wsRep.Cell(r, 6).Value = rep.Description ?? "—";
            wsRep.Cell(r, 7).Value = rep.Status;
            wsRep.Cell(r, 8).Value = rep.AdminNote ?? "—";
            wsRep.Cell(r, 9).Value = rep.CreatedAt.ToString("dd/MM/yyyy HH:mm");
        }

        StyleData(wsRep, 2, reports.Count + 1, repHeaders.Length);
        wsRep.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 7 — Tin nhắn
        // ══════════════════════════════════════════════════════
        var wsMsg = wb.Worksheets.Add("Tin nhắn");
        var msgHeaders = new[]
        {
        "ID", "Người gửi", "Người nhận",
        "Nội dung", "Đã đọc", "Thời gian"
    };

        for (int c = 0; c < msgHeaders.Length; c++)
            wsMsg.Cell(1, c + 1).Value = msgHeaders[c];
        StyleHeader(wsMsg.Row(1), msgHeaders.Length);

        for (int i = 0; i < messages.Count; i++)
        {
            var m = messages[i];
            int r = i + 2;
            wsMsg.Cell(r, 1).Value = m.Id;
            wsMsg.Cell(r, 2).Value = m.Sender?.Nickname ?? "—";
            wsMsg.Cell(r, 3).Value = m.Receiver?.Nickname ?? "—";
            wsMsg.Cell(r, 4).Value = m.Content;
            wsMsg.Cell(r, 5).Value = m.IsRead ? "Đã đọc" : "Chưa đọc";
            wsMsg.Cell(r, 6).Value = m.SentAt.ToString("dd/MM/yyyy HH:mm");
        }

        StyleData(wsMsg, 2, messages.Count + 1, msgHeaders.Length);
        wsMsg.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Sheet 8 — Gói tin nhắn
        // ══════════════════════════════════════════════════════
        var wsPkg = wb.Worksheets.Add("Gói tin nhắn");
        var pkgHeaders = new[]
        {
        "ID", "Người dùng", "Email",
        "Số tin thêm", "Trạng thái",
        "Ngày yêu cầu", "Ngày duyệt"
    };

        for (int c = 0; c < pkgHeaders.Length; c++)
            wsPkg.Cell(1, c + 1).Value = pkgHeaders[c];
        StyleHeader(wsPkg.Row(1), pkgHeaders.Length);

        for (int i = 0; i < packages.Count; i++)
        {
            var p = packages[i];
            int r = i + 2;
            wsPkg.Cell(r, 1).Value = p.Id;
            wsPkg.Cell(r, 2).Value = p.User?.Nickname ?? "—";
            wsPkg.Cell(r, 3).Value = p.User?.Email ?? "—";
            wsPkg.Cell(r, 4).Value = p.ExtraLimit;
            wsPkg.Cell(r, 5).Value = p.Status;
            wsPkg.Cell(r, 6).Value = p.RequestedAt.ToString("dd/MM/yyyy HH:mm");
            wsPkg.Cell(r, 7).Value = p.ApprovedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—";
        }

        StyleData(wsPkg, 2, packages.Count + 1, pkgHeaders.Length);
        wsPkg.Columns().AdjustToContents();

        // ══════════════════════════════════════════════════════
        // Xuất file
        // ══════════════════════════════════════════════════════
        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;

        string fileName = $"GoVibe_Export_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName
        );
    }
}