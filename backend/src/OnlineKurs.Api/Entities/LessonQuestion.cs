namespace OnlineKurs.Api.Entities;

/// <summary>Öğrencinin bir ders altında sorduğu soru ve eğitmenin yanıtı.</summary>
public class LessonQuestion
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int UserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>Yanıtlanmadıysa null.</summary>
    public string? Answer { get; set; }
    public DateTime? AnsweredAt { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public User User { get; set; } = null!;
}
