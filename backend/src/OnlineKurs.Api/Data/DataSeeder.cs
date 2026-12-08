using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Data;

/// <summary>
/// Geliştirme ortamında migration'ları uygular ve veritabanı boşsa örnek verileri yükler.
/// Örnek hesapların şifresi yapılandırmadaki "Seed:DefaultPassword" değerinden okunur.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync())
        {
            logger.LogInformation("Veritabanında kullanıcı var, örnek veri yüklenmedi.");
            return;
        }

        var password = config["Seed:DefaultPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:DefaultPassword tanımlı değil, örnek veri yüklenmedi.");
            return;
        }
        var hash = hasher.Hash(password);

        var admin = new User { FullName = "Sistem Yöneticisi", Email = "admin@onlinekurs.com", Role = Roles.Admin, PasswordHash = hash };

        var ayse = new User
        {
            FullName = "Ayşe Yılmaz", Email = "ayse@onlinekurs.com", Role = Roles.Instructor, PasswordHash = hash,
            InstructorProfile = new Instructor
            {
                Title = "Kıdemli Yazılım Geliştirici",
                Expertise = "C#, ASP.NET Core, React",
                Bio = "12 yıldır kurumsal web uygulamaları geliştiriyor; üniversitede yarı zamanlı ders veriyor."
            }
        };
        var mehmet = new User
        {
            FullName = "Mehmet Kaya", Email = "mehmet@onlinekurs.com", Role = Roles.Instructor, PasswordHash = hash,
            InstructorProfile = new Instructor
            {
                Title = "Veri Bilimci",
                Expertise = "Python, SQL, Veri Analizi",
                Bio = "Veri analitiği ve veritabanı tasarımı üzerine çalışıyor."
            }
        };
        var zeynep = new User
        {
            FullName = "Zeynep Demir", Email = "zeynep@onlinekurs.com", Role = Roles.Instructor, PasswordHash = hash,
            InstructorProfile = new Instructor
            {
                Title = "UI/UX Tasarımcı",
                Expertise = "Figma, Kullanıcı Deneyimi, Grafik Tasarım",
                Bio = "Mobil ve web arayüzleri tasarlıyor, tasarım atölyeleri düzenliyor."
            }
        };
        var ali = new User { FullName = "Ali Öztürk", Email = "ali@onlinekurs.com", Role = Roles.Student, PasswordHash = hash };
        var elif = new User { FullName = "Elif Şahin", Email = "elif@onlinekurs.com", Role = Roles.Student, PasswordHash = hash };

        db.Users.AddRange(admin, ayse, mehmet, zeynep, ali, elif);
        await db.SaveChangesAsync();

        var a = ayse.InstructorProfile!.Id;
        var m = mehmet.InstructorProfile!.Id;
        var z = zeynep.InstructorProfile!.Id;
        var now = DateTime.UtcNow;

        var courses = new List<Course>
        {
            NewCourse(a, "C# ile Programlamaya Giriş", "Yazılım", CourseLevel.Beginner, 0, now.AddDays(-40),
                "Değişkenler, koşullar, döngüler ve nesne yönelimli programlamanın temelleri.",
                ("Kurulum ve İlk Program", 15), ("Değişkenler ve Veri Tipleri", 25), ("Koşullar ve Döngüler", 30), ("Sınıflar ve Nesneler", 35)),
            NewCourse(a, "ASP.NET Core Web API Geliştirme", "Yazılım", CourseLevel.Intermediate, 349, now.AddDays(-32),
                "REST prensipleri, EF Core, JWT kimlik doğrulama ve Swagger ile API dokümantasyonu.",
                ("REST Nedir?", 20), ("Controller ve Routing", 30), ("EF Core ile Veri Erişimi", 40), ("JWT ile Kimlik Doğrulama", 35), ("Swagger ile Dokümantasyon", 20)),
            NewCourse(a, "React ile Modern Web Arayüzleri", "Yazılım", CourseLevel.Intermediate, 299, now.AddDays(-25),
                "Bileşenler, hook'lar, yönlendirme ve API ile veri alışverişi.",
                ("JSX ve Bileşenler", 25), ("State ve Props", 30), ("useEffect ve Veri Çekme", 30), ("React Router", 25)),
            NewCourse(m, "SQL'e Giriş", "Veritabanı", CourseLevel.Beginner, 149, now.AddDays(-38),
                "SELECT, JOIN, GROUP BY ve alt sorgularla ilişkisel veritabanı sorgulama.",
                ("İlişkisel Model", 20), ("SELECT ve WHERE", 25), ("JOIN Türleri", 35)),
            NewCourse(m, "PostgreSQL Performans Ayarı", "Veritabanı", CourseLevel.Advanced, 449, now.AddDays(-12),
                "İndeksler, sorgu planları ve EXPLAIN ANALYZE ile sorgu optimizasyonu.",
                ("İndeks Türleri", 30), ("EXPLAIN ANALYZE", 40)),
            NewCourse(m, "Python ile Veri Analizi", "Veri Bilimi", CourseLevel.Intermediate, 279, now.AddDays(-20),
                "Pandas ve Matplotlib ile veri temizleme, analiz ve görselleştirme.",
                ("Pandas'a Giriş", 30), ("Veri Temizleme", 35), ("Görselleştirme", 30)),
            NewCourse(z, "Figma ile Arayüz Tasarımı", "Tasarım", CourseLevel.Beginner, 199, now.AddDays(-30),
                "Çerçeveler, bileşenler, otomatik yerleşim ve prototipleme.",
                ("Figma Arayüzü", 15), ("Bileşenler ve Varyantlar", 30), ("Prototipleme", 25)),
            NewCourse(z, "Kullanıcı Deneyimi (UX) Temelleri", "Tasarım", CourseLevel.Beginner, 0, now.AddDays(-8),
                "Kullanıcı araştırması, persona, kullanıcı akışları ve kullanılabilirlik testleri.",
                ("UX Nedir?", 15), ("Persona Oluşturma", 25), ("Kullanılabilirlik Testi", 30)),
            NewCourse(z, "İleri Seviye Tasarım Sistemleri", "Tasarım", CourseLevel.Advanced, 399, now.AddDays(-3),
                "Ölçeklenebilir tasarım sistemleri ve tasarım token'ları (taslak).",
                ("Tasarım Token'ları", 30)),
        };
        courses[^1].IsPublished = false; // Eğitmenin taslak kursu: yalnızca sahibi ve admin görür.

        db.Courses.AddRange(courses);
        await db.SaveChangesAsync();

        db.Enrollments.AddRange(
            new Enrollment { UserId = ali.Id, CourseId = courses[0].Id, ProgressPercent = 75, EnrolledAt = now.AddDays(-20) },
            new Enrollment { UserId = ali.Id, CourseId = courses[1].Id, ProgressPercent = 20, EnrolledAt = now.AddDays(-10) },
            new Enrollment { UserId = ali.Id, CourseId = courses[6].Id, ProgressPercent = 0, EnrolledAt = now.AddDays(-2) },
            new Enrollment { UserId = elif.Id, CourseId = courses[0].Id, ProgressPercent = 100, EnrolledAt = now.AddDays(-30) },
            new Enrollment { UserId = elif.Id, CourseId = courses[3].Id, ProgressPercent = 50, EnrolledAt = now.AddDays(-15) },
            new Enrollment { UserId = elif.Id, CourseId = courses[5].Id, ProgressPercent = 10, EnrolledAt = now.AddDays(-5) });
        await db.SaveChangesAsync();

        logger.LogInformation("Örnek veriler yüklendi: {Users} kullanıcı, {Courses} kurs.", 6, courses.Count);
    }

    private static Course NewCourse(int instructorId, string title, string category, CourseLevel level, decimal price,
        DateTime createdAt, string description, params (string Title, int Minutes)[] lessons) => new()
    {
        InstructorId = instructorId,
        Title = title,
        Category = category,
        Level = level,
        Price = price,
        Description = description,
        IsPublished = true,
        CreatedAt = createdAt,
        Lessons = lessons.Select((l, i) => new Lesson
        {
            Title = l.Title,
            DurationMinutes = l.Minutes,
            OrderNo = i + 1,
            Content = $"{l.Title} konusunun ders notları. Bu bölümde konu örneklerle adım adım anlatılmaktadır."
        }).ToList()
    };
}
