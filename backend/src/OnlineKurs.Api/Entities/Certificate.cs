using System.Security.Cryptography;

namespace OnlineKurs.Api.Entities;

/// <summary>Bitirme sınavını geçen öğrenciye verilen, koduyla doğrulanabilen sertifika.</summary>
public class Certificate
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public int Score { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Tahmin edilemeyen yeni bir doğrulama kodu üretir.</summary>
    public static string NewCode() => "OK-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(6));

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
