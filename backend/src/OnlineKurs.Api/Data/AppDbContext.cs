using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.PasswordHash).HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Instructor>(e =>
        {
            e.ToTable("instructors");
            e.Property(i => i.Title).HasMaxLength(100);
            e.Property(i => i.Bio).HasMaxLength(2000);
            e.Property(i => i.Expertise).HasMaxLength(200);
            // Bir kullanıcının en fazla bir eğitmen profili olabilir (1-1).
            e.HasIndex(i => i.UserId).IsUnique();
            e.HasOne(i => i.User)
                .WithOne(u => u.InstructorProfile)
                .HasForeignKey<Instructor>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.ToTable("courses");
            e.Property(c => c.Title).HasMaxLength(150).IsRequired();
            e.Property(c => c.Description).HasMaxLength(4000);
            e.Property(c => c.Category).HasMaxLength(60).IsRequired();
            e.Property(c => c.Price).HasPrecision(10, 2);
            e.Property(c => c.Level).HasConversion<int>();
            e.HasIndex(c => c.Category);
            e.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Lesson>(e =>
        {
            e.ToTable("lessons");
            e.Property(l => l.Title).HasMaxLength(150).IsRequired();
            e.Property(l => l.Content).HasMaxLength(8000);
            e.Property(l => l.VideoUrl).HasMaxLength(500);
            e.HasIndex(l => new { l.CourseId, l.OrderNo });
            e.HasOne(l => l.Course)
                .WithMany(c => c.Lessons)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Enrollment>(e =>
        {
            e.ToTable("enrollments");
            // Aynı öğrenci aynı kursa iki kez kayıt olamaz.
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.HasOne(x => x.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("ck_enrollments_progress", "\"ProgressPercent\" BETWEEN 0 AND 100"));
        });
    }
}
