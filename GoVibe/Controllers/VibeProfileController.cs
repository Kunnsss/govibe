using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoVibe.Controllers;

public class VibeProfileController : Controller
{
    private readonly GoVibeDbContext _db;

    public VibeProfileController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /VibeProfile/CreateProfile ───────────────────
    public async Task<IActionResult> CreateProfile()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        // Nếu đã có profile rồi thì chuyển sang edit
        bool hasProfile = await _db.VibeProfiles.AnyAsync(vp => vp.UserId == userId);
        if (hasProfile) return RedirectToAction("EditProfile");

        return View(new VibeProfileViewModel());
    }

    // ── POST: /VibeProfile/CreateProfile ──────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProfile(VibeProfileViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid) return View(model);

        var profile = new VibeProfile
        {
            UserId = userId.Value,
            Interests = string.Join(",", model.SelectedInterests),
            PreferredVibes = string.Join(",", model.SelectedVibes),
            BudgetRange = model.BudgetRange,
            Availability = model.Availability,
            GroupPreference = model.GroupPreference,
            PersonalityType = model.PersonalityType,
            SafetyPreference = model.SafetyPreference,
            Bio = model.Bio,
            UpdatedAt = DateTime.Now
        };

        _db.VibeProfiles.Add(profile);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Trips");
    }

    // ── GET: /VibeProfile/EditProfile ─────────────────────
    public async Task<IActionResult> EditProfile()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        var profile = await _db.VibeProfiles.FirstOrDefaultAsync(vp => vp.UserId == userId);
        if (profile == null) return RedirectToAction("CreateProfile");

        var model = new VibeProfileViewModel
        {
            SelectedInterests = profile.GetInterestList(),
            SelectedVibes = profile.GetVibeList(),
            BudgetRange = profile.BudgetRange,
            Availability = profile.Availability,
            GroupPreference = profile.GroupPreference,
            PersonalityType = profile.PersonalityType,
            SafetyPreference = profile.SafetyPreference,
            Bio = profile.Bio
        };

        return View(model);
    }

    // ── POST: /VibeProfile/EditProfile ────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(VibeProfileViewModel model)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Account");

        if (!ModelState.IsValid) return View(model);

        var profile = await _db.VibeProfiles.FirstOrDefaultAsync(vp => vp.UserId == userId);
        if (profile == null) return RedirectToAction("CreateProfile");

        profile.Interests = string.Join(",", model.SelectedInterests);
        profile.PreferredVibes = string.Join(",", model.SelectedVibes);
        profile.BudgetRange = model.BudgetRange;
        profile.Availability = model.Availability;
        profile.GroupPreference = model.GroupPreference;
        profile.PersonalityType = model.PersonalityType;
        profile.SafetyPreference = model.SafetyPreference;
        profile.Bio = model.Bio;
        profile.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Trips");
    }
}