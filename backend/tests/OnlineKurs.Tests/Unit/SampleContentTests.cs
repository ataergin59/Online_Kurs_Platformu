using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Tests.Unit;

public class SampleContentTests
{
    private static AppDbContext NewDb() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task BosVeritabani_KurslarSorularVeOgrenciHareketleriTutarliYuklenir()
    {
        using var db = NewDb();

        await SampleContent.LoadAsync(db, "hash", DateTime.UtcNow);

        Assert.True(await SampleContent.IsLoadedAsync(db));
        Assert.Equal(20, await db.Courses.CountAsync(c => c.IsPublished));
        Assert.All(await db.Courses.Include(c => c.QuizQuestions).Where(c => c.IsPublished).ToListAsync(), c => Assert.Equal(5, c.QuizQuestions.Count));
        Assert.All(await db.Enrollments.Include(e => e.Completions).Include(e => e.Course.Lessons).ToListAsync(),
            e => Assert.Equal(e.Completions.Count * 100 / e.Course.Lessons.Count, e.ProgressPercent));
        // Örnek videolar yalnızca ücretsiz önizleme derslerinde ve sitenin gömebildiği biçimde olmalı.
        var videos = await db.Lessons.Where(l => l.VideoUrl != null).ToListAsync();
        Assert.Equal(11, videos.Count);
        Assert.All(videos, l => { Assert.True(l.IsFreePreview); Assert.Matches(@"^https://www\.youtube\.com/watch\?v=[\w-]{11}$", l.VideoUrl); });
        // Sınav sorusunun doğru cevabı karıştırıldıktan sonra da doğru yeri göstermeli.
        var q = await db.QuizQuestions.SingleAsync(x => x.Text.StartsWith("C#'ta 7 / 2"));
        Assert.Equal("3", new[] { q.OptionA, q.OptionB, q.OptionC, q.OptionD }[q.CorrectIndex]);
    }

    [Fact]
    public async Task EskiVeritabani_MevcutKurslarKorunur_SilinenGeriGelmez_EgitmeninYazdigiDegismez()
    {
        using var db = NewDb();
        db.Users.Add(new User
        {
            Email = "ayse@onlinekurs.com", FullName = "Ayşe Yılmaz", Role = Roles.Instructor, PasswordHash = "eski",
            InstructorProfile = new Instructor
            {
                Courses =
                {
                    new Course
                    {
                        Title = "C# ile Programlamaya Giriş", Category = "Yazılım", IsPublished = true,
                        Lessons =
                        {
                            new Lesson { Title = "Kurulum ve İlk Program", OrderNo = 1, Content = "Kurulum ve İlk Program konusunun ders notları. Bu bölümde konu örneklerle adım adım anlatılmaktadır." },
                            new Lesson { Title = "Koşullar ve Döngüler", OrderNo = 2, Content = "Eğitmenin kendi notu" }
                        }
                    }
                }
            }
        });
        await db.SaveChangesAsync();

        await SampleContent.LoadAsync(db, "yeni", DateTime.UtcNow);

        var course = await db.Courses.Include(c => c.Lessons).SingleAsync(c => c.Title == "C# ile Programlamaya Giriş");
        Assert.Contains("dotnet new console", course.Lessons.Single(l => l.OrderNo == 1).Content);
        Assert.Equal("Eğitmenin kendi notu", course.Lessons.Single(l => l.OrderNo == 2).Content);
        Assert.False(await db.Courses.AnyAsync(c => c.Title == "SQL'e Giriş"));
        Assert.True(await db.Courses.AnyAsync(c => c.Title == "İş İngilizcesi"));
        Assert.Equal("eski", (await db.Users.SingleAsync(u => u.Email == "ayse@onlinekurs.com")).PasswordHash);
    }

    [Fact]
    public async Task GercekKullanicilarinVeritabaninaOrnekIcerikEklenmez()
    {
        using var db = NewDb();
        db.Users.Add(new User { Email = "gercek@ornek.com", FullName = "Gerçek", PasswordHash = "x" });
        await db.SaveChangesAsync();

        Assert.Equal(0, await SampleContent.LoadAsync(db, "hash", DateTime.UtcNow));
        Assert.Empty(db.Courses);
    }
}
