using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Data;

/// <summary>
/// Migration'ları uygular ve veritabanı boşsa örnek hesapları, ardından örnek içeriği yükler.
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

        if (await SampleContent.IsLoadedAsync(db))
        {
            logger.LogInformation("Örnek içerik daha önce yüklenmiş.");
            return;
        }

        var password = config["Seed:DefaultPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:DefaultPassword tanımlı değil, örnek veri yüklenmedi.");
            return;
        }

        var added = await SampleContent.LoadAsync(db, hasher.Hash(password), DateTime.UtcNow);
        logger.LogInformation("Örnek içerik yüklendi: {Courses} yeni kurs.", added);
    }
}
