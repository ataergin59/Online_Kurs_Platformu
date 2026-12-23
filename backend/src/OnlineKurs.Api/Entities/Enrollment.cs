namespace OnlineKurs.Api.Entities;

/// <summary>Öğrencinin bir kursa kaydı.</summary>
public class Enrollment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    /// <summary>Tamamlanan bölümlerin yüzdesi; ProgressService tarafından hesaplanır.</summary>
    public int ProgressPercent { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public ICollection<LessonCompletion> Completions { get; set; } = new List<LessonCompletion>();
}
