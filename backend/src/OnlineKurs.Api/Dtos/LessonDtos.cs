using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public record LessonSummaryDto(int Id, string Title, int DurationMinutes, int OrderNo, bool IsFreePreview, bool IsCompleted);

public record LessonDto(int Id, int CourseId, string Title, string Content, string? VideoUrl, int DurationMinutes, int OrderNo, bool IsFreePreview);

/// <summary>Bölüm (ders) oluşturma / güncelleme isteği.</summary>
public class LessonUpsertRequest
{
    /// <example>Git Nedir?</example>
    [Required(ErrorMessage = "Bölüm başlığı zorunludur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Başlık 2-150 karakter olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    /// <example>Sürüm kontrol sistemlerinin temelleri ve Git kurulumu.</example>
    [StringLength(8000, ErrorMessage = "İçerik en fazla 8000 karakter olabilir.")]
    public string Content { get; set; } = string.Empty;

    /// <example>https://example.com/videolar/git-nedir</example>
    [Url(ErrorMessage = "Geçerli bir video adresi giriniz.")]
    [StringLength(500)]
    [RegularExpression(@"^https?://.*", ErrorMessage = "Video adresi http veya https ile başlamalıdır.")]
    public string? VideoUrl { get; set; }

    /// <example>15</example>
    [Range(1, 600, ErrorMessage = "Süre 1-600 dakika arasında olmalıdır.")]
    public int DurationMinutes { get; set; }

    /// <example>1</example>
    [Range(1, 1000, ErrorMessage = "Sıra numarası 1-1000 arasında olmalıdır.")]
    public int OrderNo { get; set; }

    /// <summary>true ise ders kursa kayıt olmadan izlenebilir.</summary>
    /// <example>false</example>
    public bool IsFreePreview { get; set; }
}
