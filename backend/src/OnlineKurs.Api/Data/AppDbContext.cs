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
    public DbSet<LessonCompletion> LessonCompletions => Set<LessonCompletion>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<LessonQuestion> LessonQuestions => Set<LessonQuestion>();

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

        modelBuilder.Entity<LessonCompletion>(e =>
        {
            e.ToTable("lesson_completions");
            e.HasIndex(x => new { x.EnrollmentId, x.LessonId }).IsUnique();
            e.HasOne(x => x.Enrollment).WithMany(x => x.Completions).HasForeignKey(x => x.EnrollmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Lesson).WithMany().HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QuizQuestion>(e =>
        {
            e.ToTable("quiz_questions");
            e.Property(q => q.Text).HasMaxLength(500).IsRequired();
            e.Property(q => q.OptionA).HasMaxLength(200).IsRequired();
            e.Property(q => q.OptionB).HasMaxLength(200).IsRequired();
            e.Property(q => q.OptionC).HasMaxLength(200).IsRequired();
            e.Property(q => q.OptionD).HasMaxLength(200).IsRequired();
            e.HasOne(q => q.Course).WithMany(c => c.QuizQuestions).HasForeignKey(q => q.CourseId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("ck_quiz_correct_index", "\"CorrectIndex\" BETWEEN 0 AND 3"));
        });

        modelBuilder.Entity<Certificate>(e =>
        {
            e.ToTable("certificates");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Code).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<CartItem>(e =>
        {
            e.ToTable("cart_items");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Favorite>(e =>
        {
            e.ToTable("favorites");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.ToTable("reviews");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Course).WithMany(c => c.Reviews).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Comment).HasMaxLength(1000);
            e.ToTable(t => t.HasCheckConstraint("ck_reviews_rating", "\"Rating\" BETWEEN 1 AND 5"));
        });

        modelBuilder.Entity<LessonQuestion>(e =>
        {
            e.ToTable("lesson_questions");
            e.Property(x => x.Text).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Answer).HasMaxLength(2000);
            e.HasOne(x => x.Lesson).WithMany().HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("orders");
            e.Property(o => o.Total).HasPrecision(10, 2);
            e.HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.ToTable("order_items");
            e.Property(i => i.CourseTitle).HasMaxLength(150).IsRequired();
            e.Property(i => i.Price).HasPrecision(10, 2);
            e.HasOne(i => i.Order).WithMany(o => o.Items).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            // Kurs silinse de sipariş geçmişi korunur.
            e.HasOne(i => i.Course).WithMany().HasForeignKey(i => i.CourseId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
