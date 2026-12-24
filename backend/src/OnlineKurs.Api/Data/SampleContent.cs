using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Api.Data;

/// <summary>
/// Örnek hesaplar, kurslar, sınav soruları ve öğrenci hareketleri.
/// Kurs metinleri Data/Seed klasöründeki JSON dosyalarından okunur.
/// Bütün veri tek SaveChanges ile yazılır; yarıda kalırsa hiçbir şey eklenmemiş olur.
/// </summary>
public static class SampleContent
{
    // Ders alanları: başlık, süre (dakika), not ve isteğe bağlı YouTube adresi.
    public sealed record SeedCourse(string Instructor, string Title, string Category, CourseLevel Level, decimal Price,
        int DaysAgo, string Description, bool Draft, List<JsonElement[]> Lessons, List<string[]> Quiz);

    private sealed record Activity(string Student, string Course, int CompletedLessons, int? Rating = null, string Comment = "");

    private static readonly (string Email, string Name, string Title, string Expertise, string Bio)[] Instructors =
    {
        ("ayse@onlinekurs.com", "Ayşe Yılmaz", "Kıdemli Yazılım Geliştirici", "C#, ASP.NET Core, React",
            "12 yıldır kurumsal web uygulamaları geliştiriyor; üniversitede yarı zamanlı ders veriyor."),
        ("mehmet@onlinekurs.com", "Mehmet Kaya", "Veri Bilimci", "Python, SQL, Veri Analizi",
            "Veri analitiği ve veritabanı tasarımı üzerine çalışıyor."),
        ("zeynep@onlinekurs.com", "Zeynep Demir", "UI/UX Tasarımcı", "Figma, Kullanıcı Deneyimi, Grafik Tasarım",
            "Mobil ve web arayüzleri tasarlıyor, tasarım atölyeleri düzenliyor."),
        ("can@onlinekurs.com", "Can Arslan", "Siber Güvenlik Uzmanı", "Güvenlik, Docker, Bulut",
            "Sistem yönetiminden güvenliğe geçti; ekiplere güvenli yayınlama konusunda destek veriyor."),
        ("derya@onlinekurs.com", "Derya Aydın", "Pazarlama ve İletişim Danışmanı", "Dijital Pazarlama, Sunum, İş İngilizcesi",
            "Küçük işletmelere pazarlama danışmanlığı yapıyor, iletişim eğitimleri veriyor.")
    };

    private static readonly (string Email, string Name)[] Students =
    {
        ("ali@onlinekurs.com", "Ali Öztürk"), ("elif@onlinekurs.com", "Elif Şahin"),
        ("burak@onlinekurs.com", "Burak Çelik"), ("selin@onlinekurs.com", "Selin Koç"),
        ("deniz@onlinekurs.com", "Deniz Aksoy"), ("mert@onlinekurs.com", "Mert Yıldız")
    };

    private const string CSharp = "C# ile Programlamaya Giriş", Api = "ASP.NET Core Web API Geliştirme", React = "React ile Modern Web Arayüzleri",
        Sql = "SQL'e Giriş", Analiz = "Python ile Veri Analizi", Figma = "Figma ile Arayüz Tasarımı", Ux = "Kullanıcı Deneyimi (UX) Temelleri",
        Git = "Git ve GitHub ile Sürüm Kontrolü", Html = "HTML ve CSS ile İlk Web Siten", Js = "JavaScript Temelleri", Python = "Python Programlamaya Giriş",
        Ml = "Makine Öğrenmesine Giriş", Renk = "Renk ve Tipografi", Guvenlik = "Siber Güvenliğe Giriş", Docker = "Docker ile Uygulama Yayınlama",
        Pazarlama = "Dijital Pazarlama Temelleri", Sunum = "Etkili Sunum ve İletişim", Ingilizce = "İş İngilizcesi";

    private static readonly Activity[] Activities =
    {
        new("ali", CSharp, 3, 5, "Konular basitten zora güzel ilerliyor, alıştırmalar işe yarıyor."),
        new("ali", Api, 1),
        new("ali", Figma, 0),
        new("ali", Git, 2, 4, "Çakışma çözme bölümü çok faydalıydı."),
        new("elif", CSharp, 4, 5, "İlk programlama kursumdu, rahatlıkla takip ettim."),
        new("elif", Sql, 1),
        new("elif", Analiz, 1),
        new("elif", Ux, 2, 4, "Persona bölümü projemde işime yaradı."),
        new("burak", Api, 5, 5, "JWT ve yetkilendirme kısmı çok net anlatılmış."),
        new("burak", React, 4, 4, "useEffect bölümünü iki kez okudum, sonunda oturdu."),
        new("burak", Docker, 2, 5, "Kısa ve öz, doğrudan uygulanabiliyor."),
        new("burak", Git, 4, 5, "Ekip projesine başlamadan önce bakılmalı."),
        new("selin", Figma, 3, 5, "Otomatik yerleşimi nihayet anladım."),
        new("selin", Ux, 3, 5, "Test bölümündeki öneriler çok pratik."),
        new("selin", Renk, 4, 4, "Kontrast konusu gözümü açtı, biraz daha örnek olabilirdi."),
        new("selin", Html, 2, 4, "Flexbox ve Grid farkı güzel özetlenmiş."),
        new("deniz", Python, 4, 5, "Sıfırdan başlayanlar için ideal."),
        new("deniz", Analiz, 3, 4, "Veri temizleme kısmı gerçek hayattan."),
        new("deniz", Ml, 1, 4, "Kavramlar sade bir dille anlatılmış."),
        new("deniz", Sql, 3, 5, "JOIN türlerini sonunda karıştırmıyorum."),
        new("mert", Guvenlik, 4, 5, "Oltalama örnekleri sayesinde artık daha dikkatliyim."),
        new("mert", Js, 1, 3, "İçerik iyi ama daha fazla alıştırma isterdim."),
        new("mert", Pazarlama, 2, 4, "Ölçüm bölümü çok işime yaradı."),
        new("mert", Sunum, 4, 5, "Dönem sunumumdan önce okudum, çok rahatladım."),
        new("mert", Ingilizce, 0)
    };

    private static readonly (string Student, string Course, int Lesson, string Text, string? Answer)[] SampleQuestions =
    {
        ("ali", CSharp, 2, "5 / 2 neden 2 çıkıyor? Sonucu double değişkene atamama rağmen değişmedi.",
            "Bölme, atamadan önce yapılır ve iki taraf da int olduğu için sonuç int olur. Birini double yapın: 5.0 / 2."),
        ("elif", CSharp, 4, "Sınıf ile nesne farkını günlük hayattan bir örnekle açıklar mısınız?", null),
        ("ali", Git, 2, "Yanlış dosyayı git add ile ekledim, commit etmeden nasıl geri alırım?", null),
        ("burak", Docker, 1, "Kapsayıcı ile sanal makine arasındaki temel fark nedir?",
            "Sanal makine kendi işletim sistemini çalıştırır, kapsayıcı ise ana makinenin çekirdeğini paylaşır. Bu yüzden daha küçüktür ve hızlı açılır.")
    };

    /// <summary>Sınav sorusu varsa örnek içerik daha önce yüklenmiş demektir.</summary>
    public static Task<bool> IsLoadedAsync(AppDbContext db) => db.QuizQuestions.AnyAsync();

    /// <summary>
    /// Örnek içeriği ekler ve eklenen kurs sayısını döner. Daha önce yalnızca ilk kursların yüklendiği
    /// veritabanında var olan kayıtları korur; sadece eksik içeriği tamamlar.
    /// </summary>
    public static async Task<int> LoadAsync(AppDbContext db, string passwordHash, DateTime now)
    {
        var isEmpty = !await db.Users.AnyAsync();
        // Örnek hesapların olmadığı dolu bir veritabanı gerçek kullanıcılara aittir; dokunulmaz.
        if (!isEmpty && !await db.Users.AnyAsync(u => u.Email == Instructors[0].Email)) return 0;

        var users = await db.Users.Include(u => u.InstructorProfile).ToDictionaryAsync(u => u.Email);
        User GetOrAdd(string email, Func<User> create)
        {
            if (users.TryGetValue(email, out var user)) return user;
            user = create();
            db.Users.Add(user);
            return users[email] = user;
        }

        GetOrAdd("admin@onlinekurs.com", () => new User
            { FullName = "Sistem Yöneticisi", Email = "admin@onlinekurs.com", Role = Roles.Admin, PasswordHash = passwordHash });
        foreach (var i in Instructors)
            GetOrAdd(i.Email, () => new User
            {
                FullName = i.Name, Email = i.Email, Role = Roles.Instructor, PasswordHash = passwordHash,
                InstructorProfile = new Instructor { Title = i.Title, Expertise = i.Expertise, Bio = i.Bio }
            });
        foreach (var s in Students)
            GetOrAdd(s.Email, () => new User { FullName = s.Name, Email = s.Email, Role = Roles.Student, PasswordHash = passwordHash });

        var courses = await db.Courses.Include(c => c.Lessons).Include(c => c.Enrollments).ToListAsync();
        var added = 0;

        // İlk kurslar yalnızca boş veritabanına eklenir (kullanıcı sildiyse geri gelmez), varsa içerikleri tamamlanır.
        foreach (var seed in ReadCourses("kurslar-ilk.json"))
        {
            var existing = courses.FirstOrDefault(c => c.Title == seed.Title);
            if (existing is not null) FillPlaceholders(existing, seed);
            else if (isEmpty) { courses.Add(AddCourse(seed)); added++; }
        }
        foreach (var seed in ReadCourses("kurslar-ek.json").Where(s => courses.All(c => c.Title != s.Title)))
        {
            courses.Add(AddCourse(seed));
            added++;
        }

        AddActivities();
        AddSampleQuestions();
        await db.SaveChangesAsync();
        return added;

        Course AddCourse(SeedCourse seed)
        {
            var course = new Course
            {
                Instructor = users[seed.Instructor].InstructorProfile!,
                Title = seed.Title, Category = seed.Category, Level = seed.Level, Price = seed.Price,
                Description = seed.Description, IsPublished = !seed.Draft, CreatedAt = now.AddDays(-seed.DaysAgo),
                Lessons = seed.Lessons.Select((l, i) => new Lesson
                {
                    Title = l[0].GetString()!, DurationMinutes = l[1].GetInt32(), Content = l[2].GetString()!,
                    OrderNo = i + 1, IsFreePreview = i == 0,
                    VideoUrl = l.Length > 3 ? l[3].GetString() : null
                }).ToList(),
                QuizQuestions = Questions(seed)
            };
            db.Courses.Add(course);
            return course;
        }

        void AddSampleQuestions()
        {
            foreach (var q in SampleQuestions)
            {
                var lesson = courses.FirstOrDefault(c => c.Title == q.Course)?.Lessons.FirstOrDefault(l => l.OrderNo == q.Lesson);
                if (lesson is null) continue;
                db.LessonQuestions.Add(new LessonQuestion
                {
                    Lesson = lesson, User = users[$"{q.Student}@onlinekurs.com"], Text = q.Text, CreatedAt = now.AddDays(-2),
                    Answer = q.Answer, AnsweredAt = q.Answer is null ? null : now.AddDays(-1)
                });
            }
        }

        void AddActivities()
        {
            var orders = new Dictionary<string, Order>();
            foreach (var a in Activities)
            {
                var student = users[$"{a.Student}@onlinekurs.com"];
                var course = courses.FirstOrDefault(c => c.Title == a.Course);
                if (course is null) continue;

                var enrollment = course.Enrollments.FirstOrDefault(e => e.UserId == student.Id && student.Id != 0);
                if (enrollment is null)
                {
                    var completed = course.Lessons.OrderBy(l => l.OrderNo).Take(a.CompletedLessons).ToList();
                    db.Enrollments.Add(new Enrollment
                    {
                        User = student, Course = course, EnrolledAt = course.CreatedAt.AddDays(1),
                        ProgressPercent = Services.ProgressService.Percent(completed.Count, course.Lessons.Count),
                        Completions = completed.Select((l, i) => new LessonCompletion { Lesson = l, CompletedAt = course.CreatedAt.AddDays(2 + i) }).ToList()
                    });
                }

                if (course.Price > 0)
                {
                    if (!orders.TryGetValue(a.Student, out var order))
                        db.Orders.Add(orders[a.Student] = order = new Order { User = student, CreatedAt = now.AddDays(-4) });
                    order.Items.Add(new OrderItem { Course = course, CourseTitle = course.Title, Price = course.Price });
                    order.Total += course.Price;
                }

                if (a.Rating is { } rating)
                    db.Reviews.Add(new Review { User = student, Course = course, Rating = rating, Comment = a.Comment, CreatedAt = now.AddDays(-3) });

                var finished = enrollment is null ? a.CompletedLessons == course.Lessons.Count : enrollment.ProgressPercent == 100;
                if (finished)
                    db.Certificates.Add(new Certificate
                    {
                        User = student, Course = course, Score = 100, IssuedAt = now.AddDays(-2), Code = Certificate.NewCode()
                    });
            }
        }
    }

    /// <summary>JSON dosyasındaki kursları okur. Dosyalar derlemeye gömülüdür.</summary>
    public static List<SeedCourse> ReadCourses(string fileName)
    {
        var assembly = typeof(SampleContent).Assembly;
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith(fileName, StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(name)!;
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        return JsonSerializer.Deserialize<List<SeedCourse>>(stream, options)!;
    }

    /// <summary>Eğitmenin değiştirmediği (otomatik üretilmiş) ders metinlerini gerçek notlarla değiştirir, sınav sorularını ekler.</summary>
    private static void FillPlaceholders(Course course, SeedCourse seed)
    {
        for (var i = 0; i < seed.Lessons.Count; i++)
        {
            var title = seed.Lessons[i][0].GetString()!;
            var lesson = course.Lessons.FirstOrDefault(l => l.Title == title && l.Content.StartsWith($"{title} konusunun ders notları."));
            if (lesson is null) continue;
            lesson.Content = seed.Lessons[i][2].GetString()!;
            lesson.IsFreePreview = i == 0;
        }
        foreach (var question in Questions(seed)) course.QuizQuestions.Add(question);
    }

    /// <summary>JSON'da ilk seçenek doğrudur; doğru cevabın yeri soruya göre değiştirilir.</summary>
    private static List<QuizQuestion> Questions(SeedCourse seed) => seed.Quiz.Select((q, i) =>
    {
        var correct = (i * 3 + seed.Title.Length) % 4;
        var options = q.Skip(2).ToList();
        options.Insert(correct, q[1]);
        return new QuizQuestion
        {
            Text = q[0], OptionA = options[0], OptionB = options[1], OptionC = options[2], OptionD = options[3], CorrectIndex = correct
        };
    }).ToList();
}
