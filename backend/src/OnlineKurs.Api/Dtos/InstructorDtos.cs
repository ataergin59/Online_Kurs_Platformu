using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public record InstructorListItemDto(int Id, string FullName, string Title, string Expertise, int CourseCount);

public record InstructorDetailDto(
    int Id,
    string FullName,
    string Title,
    string Bio,
    string Expertise,
    IReadOnlyList<CourseListItemDto> Courses);

public class InstructorProfileRequest
{
    [Required(ErrorMessage = "Unvan zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Unvan 2-100 karakter olmalıdır.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Biyografi en fazla 2000 karakter olabilir.")]
    public string Bio { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Uzmanlık alanı en fazla 200 karakter olabilir.")]
    public string Expertise { get; set; } = string.Empty;
}
