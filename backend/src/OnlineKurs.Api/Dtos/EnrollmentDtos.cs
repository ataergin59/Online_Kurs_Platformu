using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public class EnrollRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kurs seçiniz.")]
    public int CourseId { get; set; }
}

public class UpdateProgressRequest
{
    [Range(0, 100, ErrorMessage = "İlerleme yüzdesi 0-100 arasında olmalıdır.")]
    public int ProgressPercent { get; set; }
}

/// <summary>Öğrencinin kendi kayıtları listesinde görünen satır.</summary>
public record MyEnrollmentDto(
    int Id,
    int CourseId,
    string CourseTitle,
    string Category,
    string InstructorName,
    int LessonCount,
    int ProgressPercent,
    DateTime EnrolledAt);

/// <summary>Eğitmenin/adminin kursa kayıtlı öğrencileri görüntülediği satır.</summary>
public record CourseStudentDto(int EnrollmentId, int UserId, string FullName, string Email, int ProgressPercent, DateTime EnrolledAt);
