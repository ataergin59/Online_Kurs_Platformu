using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public record LessonQuestionDto(int Id, int UserId, string StudentName, string Text, DateTime CreatedAt, string? Answer, DateTime? AnsweredAt);

public class AskQuestionRequest
{
    /// <example>Döngü neden sonsuza kadar dönüyor?</example>
    [Required(ErrorMessage = "Soru boş olamaz.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Soru 5-1000 karakter olmalıdır.")]
    public string Text { get; set; } = string.Empty;
}

public class AnswerQuestionRequest
{
    /// <example>Sayacı döngünün içinde artırmanız gerekiyor.</example>
    [Required(ErrorMessage = "Yanıt boş olamaz.")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "Yanıt 2-2000 karakter olmalıdır.")]
    public string Text { get; set; } = string.Empty;
}

/// <summary>Eğitmenin kurslarının özeti. CompletionPercent: kursu bitirmiş kayıtların yüzdesi.</summary>
public record InstructorSummaryDto(int StudentCount, int EnrollmentCount, int CompletionPercent, decimal Revenue,
    IReadOnlyList<PendingQuestionDto> PendingQuestions);

public record PendingQuestionDto(int Id, int CourseId, string CourseTitle, string Category, int LessonId, string LessonTitle,
    string StudentName, string Text, DateTime CreatedAt);
