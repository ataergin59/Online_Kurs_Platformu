using Microsoft.Extensions.Caching.Memory;

namespace OnlineKurs.Api.Services;

/// <summary>Aynı e-posta için art arda hatalı şifre denemelerini sınırlar (kaba kuvvet saldırısına karşı).</summary>
public interface ILoginThrottle
{
    /// <summary>Hesap beklemedeyse kalan süre, değilse null.</summary>
    TimeSpan? RetryAfter(string email);
    void RecordFailure(string email);
    void Reset(string email);
}

/// <summary>Sayaçlar bellekte tutulur; süre dolunca kendiliğinden silinir.</summary>
public class LoginThrottle : ILoginThrottle
{
    public const int MaxFailures = 5;
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _cache;

    public LoginThrottle(IMemoryCache cache) => _cache = cache;

    private sealed class Counter
    {
        public int Failures;
        public DateTimeOffset Until;
    }

    private static string Key(string email) => "giris:" + email.Trim().ToLowerInvariant();

    public TimeSpan? RetryAfter(string email)
    {
        if (!_cache.TryGetValue(Key(email), out Counter? counter)) return null;
        lock (counter!)
        {
            var left = counter.Until - DateTimeOffset.UtcNow;
            return counter.Failures >= MaxFailures && left > TimeSpan.Zero ? left : null;
        }
    }

    public void RecordFailure(string email)
    {
        var key = Key(email);
        var counter = _cache.GetOrCreate(key, e =>
        {
            e.AbsoluteExpirationRelativeToNow = Window;
            return new Counter();
        })!;
        lock (counter)
        {
            counter.Failures++;
            counter.Until = DateTimeOffset.UtcNow + Window;
            // Süre her hatalı denemede yeniden başlar.
            _cache.Set(key, counter, Window);
        }
    }

    public void Reset(string email) => _cache.Remove(Key(email));
}
