using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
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
    DateTime CreatedAt,
    double? AverageRating,
    int ReviewCount)
{
    /// <summary>Kurs listesi, favoriler ve eğitmen sayfasında ortak kullanılan sorgu dönüşümü.</summary>
    public static readonly Expression<Func<Course, CourseListItemDto>> FromCourse = c => new CourseListItemDto(
        c.Id, c.Title, c.Category, c.Level, c.Price, c.IsPublished,
        c.InstructorId, c.Instructor.User.FullName,
        c.Lessons.Count, c.Enrollments.Count, c.CreatedAt,
        c.Reviews.Average(r => (double?)r.Rating), c.Reviews.Count);
}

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
    double? AverageRating,
    int ReviewCount,
    bool HasQuiz,
    bool IsEnrolled,
    int? EnrollmentId,
    int ProgressPercent,
    bool IsPurchased,
    bool IsInCart,
    bool IsFavorite,
    string? CertificateCode,
    IReadOnlyList<LessonSummaryDto> Lessons);

/// <summary>Kurs oluşturma / güncelleme isteği.</summary>
public class CourseUpsertRequest
{
    /// <example>Git ve GitHub ile Sürüm Kontrolü</example>
    [Required(ErrorMessage = "Kurs başlığı zorunludur.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık 3-150 karakter olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    /// <example>Commit, branch, merge ve pull request akışları.</example>
    [StringLength(4000, ErrorMessage = "Açıklama en fazla 4000 karakter olabilir.")]
    public string Description { get; set; } = string.Empty;

    /// <example>Yazılım</example>
    [Required(ErrorMessage = "Kategori zorunludur.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Kategori 2-60 karakter olmalıdır.")]
    public string Category { get; set; } = string.Empty;

    /// <example>Beginner</example>
    [EnumDataType(typeof(CourseLevel), ErrorMessage = "Geçersiz seviye.")]
    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    /// <example>149.90</example>
    [Range(0, 100000, ErrorMessage = "Fiyat 0 ile 100000 arasında olmalıdır.")]
    public decimal Price { get; set; }

    /// <summary>false ise kursu yalnızca sahibi eğitmen ve Admin görür.</summary>
    /// <example>true</example>
    public bool IsPublished { get; set; }

    /// <summary>Yalnızca Admin kullanır: kursun atanacağı eğitmen. Eğitmenler kendi adına oluşturur.</summary>
    public int? InstructorId { get; set; }
}
