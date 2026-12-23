namespace OnlineKurs.Api.Entities;

/// <summary>Kurs bitirme sınavındaki dört seçenekli soru.</summary>
public class QuizQuestion
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    /// <summary>Doğru seçeneğin sırası (0 = A, 3 = D).</summary>
    public int CorrectIndex { get; set; }

    public Course Course { get; set; } = null!;
}
