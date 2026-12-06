namespace OnlineKurs.Api.Entities;

/// <summary>Eğitmen profili. Her eğitmen bir kullanıcı hesabına bağlıdır.</summary>
public class Instructor
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Expertise { get; set; } = string.Empty;

    public User User { get; set; } = null!;
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
