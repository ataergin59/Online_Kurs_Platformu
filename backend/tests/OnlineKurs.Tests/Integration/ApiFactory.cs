using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Integration;

/// <summary>
/// API'yi bellekte ayağa kaldırır. PostgreSQL yerine her fabrika için ayrı bir EF Core InMemory veritabanı kullanılır,
/// böylece testler harici bir veritabanı gerektirmeden HTTP seviyesinde çalışır.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "test-" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=yok;Database=yok");
        builder.UseSetting("Jwt:Key", "entegrasyon-testleri-icin-otuz-iki-karakterden-uzun-anahtar");
        builder.UseSetting("Seed:Enabled", "false");

        builder.ConfigureServices(services =>
        {
            var npgsql = services.Single(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            services.Remove(npgsql);
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_dbName));
        });
    }

    /// <summary>Yeni bir kullanıcı kaydeder ve token eklenmiş bir HttpClient döner.</summary>
    public async Task<(HttpClient Client, AuthResponse Auth)> CreateUserAsync(string role, string? email = null)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            fullName = $"Test {role}",
            email = email ?? $"{role.ToLowerInvariant()}-{Guid.NewGuid():N}@test.com",
            password = "Sifre1234",
            role
        });
        response.EnsureSuccessStatusCode();
        var auth = (await response.Content.ReadFromJsonAsync<AuthResponse>(TestJson.Options))!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return (client, auth);
    }

    /// <summary>Verilen eğitmen istemcisiyle yayınlanmış bir kurs ve bir bölüm oluşturur.</summary>
    public static async Task<(int CourseId, int LessonId)> CreateCourseWithLessonAsync(HttpClient instructor, bool published = true, decimal price = 0)
    {
        var course = await instructor.PostAsJsonAsync("/api/courses", new
        {
            title = "Test Kursu " + Guid.NewGuid().ToString("N")[..6],
            description = "Açıklama",
            category = "Test",
            level = "Beginner",
            price,
            isPublished = published
        });
        course.EnsureSuccessStatusCode();
        var courseId = (await course.Content.ReadFromJsonAsync<CourseDetailDto>(TestJson.Options))!.Id;

        var lesson = await instructor.PostAsJsonAsync($"/api/courses/{courseId}/lessons", new
        {
            title = "Giriş", content = "Gizli ders içeriği", durationMinutes = 10, orderNo = 1
        });
        lesson.EnsureSuccessStatusCode();
        var lessonId = (await lesson.Content.ReadFromJsonAsync<LessonDto>(TestJson.Options))!.Id;
        return (courseId, lessonId);
    }
}

public static class TestJson
{
    public static readonly System.Text.Json.JsonSerializerOptions Options = new(System.Text.Json.JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };
}
