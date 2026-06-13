using GoVibe.Data;
using GoVibe.Models;
using GoVibe.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace GoVibe.Controllers;

public class AccountController : Controller
{
    private readonly GoVibeDbContext _db;

    public AccountController(GoVibeDbContext db)
    {
        _db = db;
    }

    // ── GET: /Account/Register ─────────────────────────────
    public IActionResult Register() => View();

    // ── POST: /Account/Register ────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // Kiểm tra email đã tồn tại chưa
        bool emailExists = await _db.Users.AnyAsync(u => u.Email == model.Email);
        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email này đã được sử dụng.");
            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName,
            Nickname = model.Nickname,
            Email = model.Email,
            Password = HashPassword(model.Password),
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth,
            City = model.City,
            Role = "User",
            Status = "Active"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Tự động đăng nhập sau khi đăng ký
        SetSession(user);

        return RedirectToAction("CreateProfile", "VibeProfile");
    }

    // ── GET: /Account/Login ────────────────────────────────
    public IActionResult Login() => View();

    // ── POST: /Account/Login ───────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == model.Email);

        if (user == null || !VerifyPassword(model.Password, user.Password))
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        if (user.Status == "Locked")
        {
            ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị khóa.");
            return View(model);
        }

        SetSession(user);

        // Phân quyền redirect
        if (user.Role == "Admin")
            return RedirectToAction("Index", "Admin");

        return RedirectToAction("Index", "Trips");
    }

    // ── GET: /Account/Logout ───────────────────────────────
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    // ── GET: /Account/AccessDenied ─────────────────────────
    public IActionResult AccessDenied() => View();

    // ── Helpers ────────────────────────────────────────────
    private void SetSession(User user)
    {
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Nickname", user.Nickname);
        HttpContext.Session.SetString("Role", user.Role);
        HttpContext.Session.SetString("Avatar", user.Avatar ?? "");
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static bool VerifyPassword(string input, string hashed)
        => HashPassword(input) == hashed;
}