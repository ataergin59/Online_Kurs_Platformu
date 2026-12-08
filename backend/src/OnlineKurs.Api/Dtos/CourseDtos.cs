using System.ComponentModel.DataAnnotations;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Api.Dtos;

public record CourseListItemDto(
    int Id,
    string Title,
    string Category,
    CourseLevel Level,
    decimal Price,
    bool IsPublished,
    int InstructorId,
    string InstructorName,
    int LessonCount,
    int EnrollmentCount,
    DateTime CreatedAt);

public record CourseDetailDto(
    int Id,
    string Title,
    string Description,
    string Category,
    CourseLevel Level,
    decimal Price,
    bool IsPublished,
    int InstructorId,
    string InstructorName,
    int EnrollmentCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsEnrolled,
    IReadOnlyList<LessonSummaryDto> Lessons);

/// <summary>Kurs oluşturma / güncelleme isteği.</summary>
public class CourseUpsertRequest
{
    [Required(ErrorMessage = "Kurs başlığı zorunludur.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık 3-150 karakter olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(4000, ErrorMessage = "Açıklama en fazla 4000 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Kategori 2-60 karakter olmalıdır.")]
    public string Category { get; set; } = string.Empty;

    [EnumDataType(typeof(CourseLevel), ErrorMessage = "Geçersiz seviye.")]
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [Range(0, 100000, ErrorMessage = "Fiyat 0 ile 100000 arasında olmalıdır.")]
    public decimal Price { get; set; }

    public bool IsPublished { get; set; }

    /// <summary>Yalnızca Admin kullanır: kursun atanacağı eğitmen. Eğitmenler kendi adına oluşturur.</summary>
    public int? InstructorId { get; set; }
}
