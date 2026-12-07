using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public record LessonSummaryDto(int Id, string Title, int DurationMinutes, int OrderNo);

public record LessonDto(int Id, int CourseId, string Title, string Content, string? VideoUrl, int DurationMinutes, int OrderNo);

/// <summary>Bölüm (ders) oluşturma / güncelleme isteği.</summary>
public class LessonUpsertRequest
{
    [Required(ErrorMessage = "Bölüm başlığı zorunludur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Başlık 2-150 karakter olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(8000, ErrorMessage = "İçerik en fazla 8000 karakter olabilir.")]
    public string Content { get; set; } = string.Empty;

    [Url(ErrorMessage = "Geçerli bir video adresi giriniz.")]
    [StringLength(500)]
    [RegularExpression(@"^https?://.*", ErrorMessage = "Video adresi http veya https ile başlamalıdır.")]
    public string? VideoUrl { get; set; }

    [Range(1, 600, ErrorMessage = "Süre 1-600 dakika arasında olmalıdır.")]
    public int DurationMinutes { get; set; }

    [Range(1, 1000, ErrorMessage = "Sıra numarası 1-1000 arasında olmalıdır.")]
    public int OrderNo { get; set; }
}
