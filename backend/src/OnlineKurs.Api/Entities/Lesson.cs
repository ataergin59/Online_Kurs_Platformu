namespace OnlineKurs.Api.Entities;

/// <summary>Kursa ait bölüm (ders).</summary>
public class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public int DurationMinutes { get; set; }
    public int OrderNo { get; set; }
    /// <summary>true ise ders kayıt olmadan da izlenebilir.</summary>
    public bool IsFreePreview { get; set; }

    public Course Course { get; set; } = null!;
}
