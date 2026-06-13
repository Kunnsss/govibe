using GoVibe.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


var builder = WebApplication.CreateBuilder(args);

// ── DbContext ──────────────────────────────────────────────
builder.Services.AddDbContext<GoVibeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GoVibeDb")));
builder.Services.AddSignalR();

// ── Session (dùng cho login thủ công) ─────────────────────
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();



if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();         // phải trước UseAuthorization
app.UseAuthorization();
app.MapHub<GoVibe.Hubs.ChatHub>("/chatHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



app.Run();