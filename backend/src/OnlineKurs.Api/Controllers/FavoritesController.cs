using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Öğrencinin favori kursları.</summary>
[ApiController]
[Tags("7. Favoriler")]
[Produces("application/json")]
[Route("api/favorites")]
[Authorize(Roles = Roles.Student)]
public class FavoritesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public FavoritesController(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    /// <summary>Favori kursları listeler.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CourseListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<CourseListItemDto>>> GetAll()
    {
        var userId = _current.UserId;
        var courses = await _db.Favorites.AsNoTracking()
            .Where(f => f.UserId == userId && f.Course.IsPublished)
            .OrderByDescending(f => f.AddedAt)
            .Select(f => f.Course)
            .Select(CourseListItemDto.FromCourse)
            .ToListAsync();
        return Ok(courses);
    }

    /// <summary>Kursu favorilere ekler (zaten ekliyse değişiklik yapmaz).</summary>
    [HttpPut("{courseId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(int courseId)
    {
        var userId = _current.UserId;
        if (!await _db.Courses.AnyAsync(c => c.Id == courseId && c.IsPublished)) return NotFound();
        if (!await _db.Favorites.AnyAsync(f => f.UserId == userId && f.CourseId == courseId))
        {
            _db.Favorites.Add(new Favorite { UserId = userId, CourseId = courseId });
            await _db.SaveChangesAsync();
        }
        return NoContent();
    }

    /// <summary>Kursu favorilerden çıkarır.</summary>
    [HttpDelete("{courseId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Remove(int courseId)
    {
        var userId = _current.UserId;
        _db.Favorites.RemoveRange(await _db.Favorites.Where(f => f.UserId == userId && f.CourseId == courseId).ToListAsync());
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
