using System.ComponentModel.DataAnnotations;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Api.Dtos;

/// <summary>Kurs listesi sorgu parametreleri (arama, filtre, sıralama, sayfalama).</summary>
public class CourseQuery : IValidatableObject
{
    /// <summary>Başlık veya açıklamada geçen metin (büyük/küçük harf duyarsız).</summary>
    [StringLength(100, ErrorMessage = "Arama metni en fazla 100 karakter olabilir.")]
    public string? Search { get; set; }

    [StringLength(60)]
    public string? Category { get; set; }

    public CourseLevel? Level { get; set; }

    public int? InstructorId { get; set; }

    [Range(0, 100000, ErrorMessage = "Minimum fiyat 0-100000 arasında olmalıdır.")]
    public decimal? MinPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Maksimum fiyat 0-100000 arasında olmalıdır.")]
    public decimal? MaxPrice { get; set; }

    /// <summary>newest | oldest | title | price_asc | price_desc | popular | rating</summary>
    [RegularExpression("^(newest|oldest|title|price_asc|price_desc|popular|rating)$",
        ErrorMessage = "Sıralama: newest, oldest, title, price_asc, price_desc, popular veya rating olmalıdır.")]
    public string Sort { get; set; } = "newest";

    [Range(1, 1_000_000, ErrorMessage = "Sayfa numarası 1 ile 1000000 arasında olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu 1-50 arasında olmalıdır.")]
    public int PageSize { get; set; } = 9;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice is not null && MaxPrice is not null && MinPrice > MaxPrice)
            yield return new ValidationResult("Minimum fiyat maksimum fiyattan büyük olamaz.", new[] { nameof(MinPrice) });
    }
}
