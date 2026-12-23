namespace OnlineKurs.Api.Entities;

/// <summary>Kursa kayıtlı öğrencinin puanı (1-5) ve yorumu.</summary>
public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
