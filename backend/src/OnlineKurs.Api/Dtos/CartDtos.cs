using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public class AddToCartRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kurs seçiniz.")]
    public int CourseId { get; set; }
}

public record CartItemDto(int CourseId, string Title, string Category, string InstructorName, decimal Price);

public record CartDto(IReadOnlyList<CartItemDto> Items, decimal Total);

public record OrderItemDto(int? CourseId, string CourseTitle, decimal Price);

public record OrderDto(int Id, decimal Total, DateTime CreatedAt, IReadOnlyList<OrderItemDto> Items);
