using Microsoft.EntityFrameworkCore;
using GoVibe.Models;

namespace GoVibe.Data;

public class GoVibeDbContext : DbContext
{
    public GoVibeDbContext(DbContextOptions<GoVibeDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<VibeProfile> VibeProfiles { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<JoinRequest> JoinRequests { get; set; }
    public DbSet<TripMember> TripMembers { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<BlockMatch> BlockMatches { get; set; }

    public DbSet<Message> Messages { get; set; }
    public DbSet<MessagePackage> MessagePackages { get; set; }
    public DbSet<MessageSetting> MessageSettings { get; set; }
    public DbSet<VibeMatchConsent> VibeMatchConsents { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── User ──────────────────────────────────────────────
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // ── VibeProfile ───────────────────────────────────────
        modelBuilder.Entity<VibeProfile>()
            .HasOne(vp => vp.User)
            .WithOne(u => u.VibeProfile)
            .HasForeignKey<VibeProfile>(vp => vp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── Trip ──────────────────────────────────────────────
        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Creator)
            .WithMany(u => u.CreatedTrips)
            .HasForeignKey(t => t.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // ── JoinRequest ───────────────────────────────────────
        modelBuilder.Entity<JoinRequest>()
            .HasIndex(jr => new { jr.UserId, jr.TripId })
            .IsUnique();

        modelBuilder.Entity<JoinRequest>()
            .HasOne(jr => jr.User)
            .WithMany(u => u.JoinRequests)
            .HasForeignKey(jr => jr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<JoinRequest>()
            .HasOne(jr => jr.Trip)
            .WithMany(t => t.JoinRequests)
            .HasForeignKey(jr => jr.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JoinRequest>()
            .HasOne(jr => jr.ApprovedByUser)
            .WithMany()
            .HasForeignKey(jr => jr.ApprovedBy)
            .OnDelete(DeleteBehavior.SetNull);

        // ── TripMember ────────────────────────────────────────
        modelBuilder.Entity<TripMember>()
            .HasIndex(tm => new { tm.TripId, tm.UserId })
            .IsUnique();

        modelBuilder.Entity<TripMember>()
            .HasOne(tm => tm.Trip)
            .WithMany(t => t.TripMembers)
            .HasForeignKey(tm => tm.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TripMember>()
            .HasOne(tm => tm.User)
            .WithMany(u => u.TripMembers)
            .HasForeignKey(tm => tm.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Feedback ──────────────────────────────────────────
        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.FromUser)
            .WithMany()
            .HasForeignKey(f => f.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.ToUser)
            .WithMany()
            .HasForeignKey(f => f.ToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Feedback>()
            .HasOne(f => f.Trip)
            .WithMany(t => t.Feedbacks)
            .HasForeignKey(f => f.TripId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Report ────────────────────────────────────────────
        modelBuilder.Entity<Report>()
            .HasOne(r => r.Reporter)
            .WithMany(u => u.SentReports)
            .HasForeignKey(r => r.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Report>()
            .HasOne(r => r.ReportedUser)
            .WithMany()
            .HasForeignKey(r => r.ReportedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Report>()
            .HasOne(r => r.Trip)
            .WithMany(t => t.Reports)
            .HasForeignKey(r => r.TripId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── BlockMatch ────────────────────────────────────────
        modelBuilder.Entity<BlockMatch>()
            .HasIndex(bm => new { bm.UserId, bm.BlockedId })
            .IsUnique();

        modelBuilder.Entity<BlockMatch>()
            .HasOne(bm => bm.User)
            .WithMany(u => u.BlockedUsers)
            .HasForeignKey(bm => bm.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BlockMatch>()
            .HasOne(bm => bm.BlockedUser)
            .WithMany()
            .HasForeignKey(bm => bm.BlockedId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
    .HasOne(m => m.Sender)
    .WithMany()
    .HasForeignKey(m => m.SenderId)
    .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany()
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MessagePackage>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MessagePackage>()
            .HasOne(p => p.ApprovedByUser)
            .WithMany()
            .HasForeignKey(p => p.ApprovedBy)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<VibeMatchConsent>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<MessageSetting>()
     .HasOne(s => s.UpdatedByUser)
     .WithMany()
     .HasForeignKey(s => s.UpdatedBy)
     .OnDelete(DeleteBehavior.SetNull);


    }
}