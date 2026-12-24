using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

// ---------- Bitirme sınavı ----------

public record QuizQuestionDto(int Id, string Text, IReadOnlyList<string> Options);

/// <summary>Öğrenciye gösterilen sınav; doğru cevaplar gönderilmez.</summary>
public record QuizDto(int CourseId, string CourseTitle, int PassScore, IReadOnlyList<QuizQuestionDto> Questions);

/// <summary>Kursu yöneten eğitmenin gördüğü soru (doğru cevapla birlikte).</summary>
public record QuizQuestionManageDto(int Id, string Text, IReadOnlyList<string> Options, int CorrectIndex);

public class QuizQuestionRequest : IValidatableObject
{
    /// <example>Git'te değişiklikleri kaydeden komut hangisidir?</example>
    [Required(ErrorMessage = "Soru metni zorunludur.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Soru 5-500 karakter olmalıdır.")]
    public string Text { get; set; } = string.Empty;

    /// <example>["git commit", "git push", "git init", "git clone"]</example>
    [Required(ErrorMessage = "Seçenekler zorunludur.")]
    public List<string> Options { get; set; } = new();

    /// <summary>Doğru seçeneğin sırası: 0 = A, 1 = B, 2 = C, 3 = D.</summary>
    [Range(0, 3, ErrorMessage = "Doğru seçeneği işaretleyiniz.")]
    public int CorrectIndex { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Options.Count != 4 || Options.Any(o => string.IsNullOrWhiteSpace(o) || o.Length > 200 || o.Contains('\0')))
            yield return new ValidationResult("Dört seçeneğin de 1-200 karakter olması gerekir.", new[] { nameof(Options) });
    }
}

public class QuizAnswer
{
    public int QuestionId { get; set; }
    [Range(0, 3, ErrorMessage = "Seçenek 0-3 arasında olmalıdır.")]
    public int OptionIndex { get; set; }
}

public class QuizAttemptRequest
{
    [Required(ErrorMessage = "Cevaplar zorunludur.")]
    public List<QuizAnswer> Answers { get; set; } = new();
}

public record QuizResultDto(int Score, bool Passed, int CorrectCount, int QuestionCount,
    IReadOnlyList<int> WrongQuestionIds, string? CertificateCode);

// ---------- Sertifika ----------

public record CertificateDto(string Code, string StudentName, int CourseId, string CourseTitle,
    string InstructorName, int TotalMinutes, int Score, DateTime IssuedAt, string Category);

// ---------- Değerlendirme ----------

public record ReviewDto(int Id, int UserId, string FullName, int Rating, string Comment, DateTime CreatedAt);

public class ReviewRequest
{
    /// <example>5</example>
    [Range(1, 5, ErrorMessage = "Puan 1-5 arasında olmalıdır.")]
    public int Rating { get; set; }

    /// <example>Anlatım çok açıktı, örnekler işime yaradı.</example>
    [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
    public string Comment { get; set; } = string.Empty;
}
