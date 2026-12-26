using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>().WithMany().HasForeignKey(e => e.ClubId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>().WithMany().HasForeignKey(r => r.MemberId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>().WithMany().HasForeignKey(r => r.EventId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    // Seed: 3 câu lạc bộ, 2 sự kiện (một sự kiện sức chứa 2 để demo "đầy"), 3 thành viên.
    // Chỉ seed khi bảng Clubs còn trống (chạy lại nhiều lần không bị nhân đôi).
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct)) return;

        var club1 = Club.Create("Câu lạc bộ Lập trình", "CLB dành cho sinh viên yêu thích lập trình");
        var club2 = Club.Create("Câu lạc bộ Robotics", "CLB nghiên cứu về robot và AI");
        var club3 = Club.Create("Câu lạc bộ Tiếng Anh", "CLB phát triển kỹ năng tiếng Anh");
        Clubs.AddRange(club1, club2, club3);

        var event1 = Event.Create("Hackathon mùa hè 2025", club1.Id,
            DateTime.UtcNow.AddDays(30), 50, "Cuộc thi lập trình 24h", "Hội trường A");
        var event2 = Event.Create("Workshop Arduino cơ bản", club2.Id,
            DateTime.UtcNow.AddDays(14), 2, "Hướng dẫn sử dụng Arduino", "Phòng Lab 2");
        Events.AddRange(event1, event2);

        var m1 = Member.Create("SV001", "Nguyễn Văn An", "an.nguyen@student.edu.vn");
        var m2 = Member.Create("SV002", "Trần Thị Bình", "binh.tran@student.edu.vn");
        var m3 = Member.Create("SV003", "Lê Minh Cường", "cuong.le@student.edu.vn");
        Members.AddRange(m1, m2, m3);

        await SaveChangesAsync(ct);
    }
}
