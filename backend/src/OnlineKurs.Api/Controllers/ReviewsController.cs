using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Kurs puanları ve yorumları.</summary>
[ApiController]
[Tags("8. Değerlendirmeler")]
[Produces("application/json")]
[Route("api/courses/{courseId:int}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ICourseAccess _access;

    public ReviewsController(AppDbContext db, ICurrentUser current, ICourseAccess access)
    {
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Kursun değerlendirmelerini yeniden eskiye listeler.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetAll(int courseId)
    {
        if (!await (await _access.VisibleCoursesAsync()).AnyAsync(c => c.Id == courseId)) return NotFound();
        return Ok(await _db.Reviews.AsNoTracking()
            .Where(r => r.CourseId == courseId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.UserId, r.User.FullName, r.Rating, r.Comment, r.CreatedAt))
            .ToListAsync());
    }

    /// <summary>Öğrencinin kendi değerlendirmesini ekler veya günceller (yalnızca kursa kayıtlıysa).</summary>
    [HttpPut("me")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ReviewDto>> Save(int courseId, ReviewRequest request)
    {
        var userId = _current.UserId;
        if (!await _db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId)) return Forbid();

        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.UserId == userId && r.CourseId == courseId);
        if (review is null)
        {
            review = new Review { UserId = userId, CourseId = courseId };
            _db.Reviews.Add(review);
        }
        review.Rating = request.Rating;
        review.Comment = request.Comment.Trim();
        review.CreatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var fullName = await _db.Users.Where(u => u.Id == userId).Select(u => u.FullName).FirstAsync();
        return Ok(new ReviewDto(review.Id, userId, fullName, review.Rating, review.Comment, review.CreatedAt));
    }

    /// <summary>Değerlendirmeyi siler (sahibi veya Admin).</summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int courseId, int id)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.CourseId == courseId);
        if (review is null) return NotFound();
        if (!_current.IsAdmin && review.UserId != _current.UserId) return Forbid();
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
