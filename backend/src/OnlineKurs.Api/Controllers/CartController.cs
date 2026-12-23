using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Ücretli kurslar için sepet ve siparişler.</summary>
[ApiController]
[Tags("6. Sepet ve Siparişler")]
[Produces("application/json")]
[Route("api/cart")]
[Authorize(Roles = Roles.Student)]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public CartController(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    /// <summary>Öğrencinin sepetini ve toplam tutarı döner.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CartDto>> Get() => Ok(await BuildCartAsync());

    /// <summary>Ücretli bir kursu sepete ekler.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CartDto>> Add(AddToCartRequest request)
    {
        var userId = _current.UserId;
        var course = await _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CourseId && c.IsPublished);
        if (course is null) return NotFound();
        if (course.Price == 0)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Bu kurs ücretsiz, doğrudan kayıt olabilirsiniz.");
        if (await _db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == course.Id))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu kursa zaten kayıtlısınız.");
        if (await _db.CartItems.AnyAsync(i => i.UserId == userId && i.CourseId == course.Id))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu kurs zaten sepetinizde.");

        _db.CartItems.Add(new CartItem { UserId = userId, CourseId = course.Id });
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), null, await BuildCartAsync());
    }

    /// <summary>Kursu sepetten çıkarır.</summary>
    [HttpDelete("{courseId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(int courseId)
    {
        var userId = _current.UserId;
        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.UserId == userId && i.CourseId == courseId);
        if (item is null) return NotFound();
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Sepeti satın alır: sipariş oluşturur ve öğrenciyi kurslara kaydeder.</summary>
    /// <remarks>Ödeme demo amaçlıdır; kart bilgisi istenmez ve para çekilmez.</remarks>
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OrderDto>> Checkout()
    {
        var userId = _current.UserId;
        var cart = await _db.CartItems.Include(i => i.Course).Where(i => i.UserId == userId).ToListAsync();
        var enrolled = await _db.Enrollments.Where(e => e.UserId == userId).Select(e => e.CourseId).ToListAsync();
        var courses = cart.Select(i => i.Course).Where(c => c.IsPublished && !enrolled.Contains(c.Id)).ToList();
        if (courses.Count == 0)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Sepetinizde satın alınabilecek kurs yok.");

        var order = new Order
        {
            UserId = userId,
            Total = courses.Sum(c => c.Price),
            Items = courses.Select(c => new OrderItem { CourseId = c.Id, CourseTitle = c.Title, Price = c.Price }).ToList()
        };
        // Sipariş, kayıtlar ve sepetin boşaltılması tek SaveChanges ile (tek işlemde) yapılır.
        _db.Orders.Add(order);
        _db.Enrollments.AddRange(courses.Select(c => new Enrollment { UserId = userId, CourseId = c.Id }));
        _db.CartItems.RemoveRange(cart);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrders), null, ToDto(order));
    }

    /// <summary>Öğrencinin geçmiş siparişlerini listeler.</summary>
    [HttpGet("~/api/orders/me")]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var userId = _current.UserId;
        var orders = await _db.Orders.AsNoTracking().Include(o => o.Items)
            .Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return Ok(orders.Select(ToDto));
    }

    private async Task<CartDto> BuildCartAsync()
    {
        var userId = _current.UserId;
        var items = await _db.CartItems.AsNoTracking()
            .Where(i => i.UserId == userId && i.Course.IsPublished)
            .OrderBy(i => i.AddedAt)
            .Select(i => new CartItemDto(i.CourseId, i.Course.Title, i.Course.Category, i.Course.Instructor.User.FullName, i.Course.Price))
            .ToListAsync();
        return new CartDto(items, items.Sum(i => i.Price));
    }

    private static OrderDto ToDto(Order o) => new(o.Id, o.Total, o.CreatedAt,
        o.Items.Select(i => new OrderItemDto(i.CourseId, i.CourseTitle, i.Price)).ToList());
}
