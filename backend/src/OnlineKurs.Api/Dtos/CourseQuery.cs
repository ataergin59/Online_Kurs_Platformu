using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

/// <summary>Kurs listesi sorgu parametreleri.</summary>
public class CourseQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "Sayfa numarası 1 veya daha büyük olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu 1-50 arasında olmalıdır.")]
    public int PageSize { get; set; } = 9;
}
