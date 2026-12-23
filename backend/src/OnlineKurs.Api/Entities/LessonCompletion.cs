namespace OnlineKurs.Api.Entities;

/// <summary>Öğrencinin bir kayıt içinde tamamladığı bölüm. Kurs ilerlemesi bu kayıtlardan hesaplanır.</summary>
public class LessonCompletion
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public int LessonId { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    public Enrollment Enrollment { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
}
