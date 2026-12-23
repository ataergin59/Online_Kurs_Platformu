using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public class EnrollRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kurs seçiniz.")]
    public int CourseId { get; set; }
}

public class UpdateProgressRequest
{
    /// <summary>Tamamlanan (veya geri alınan) bölüm.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir bölüm seçiniz.")]
    public int LessonId { get; set; }

    /// <summary>true: bölüm tamamlandı, false: işaret kaldırıldı.</summary>
    /// <example>true</example>
    public bool Completed { get; set; } = true;
}

/// <summary>Öğrencinin kendi kayıtları listesinde görünen satır.</summary>
public record MyEnrollmentDto(
    int Id,
    int CourseId,
    string CourseTitle,
    string Category,
    string InstructorName,
    int LessonCount,
    int CompletedLessonCount,
    int ProgressPercent,
    int? NextLessonId,
    string? NextLessonTitle,
    bool HasQuiz,
    string? CertificateCode,
    DateTime EnrolledAt);

/// <summary>Eğitmenin/adminin kursa kayıtlı öğrencileri görüntülediği satır.</summary>
public record CourseStudentDto(int EnrollmentId, int UserId, string FullName, string Email, int ProgressPercent, DateTime EnrolledAt);
