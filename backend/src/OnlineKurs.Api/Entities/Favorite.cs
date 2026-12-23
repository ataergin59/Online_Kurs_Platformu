namespace OnlineKurs.Api.Entities;

/// <summary>Öğrencinin favorilerine eklediği kurs.</summary>
public class Favorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
