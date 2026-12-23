using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Bir kursa ait bölümler (dersler).</summary>
[ApiController]
[Tags("3. Bölümler (Dersler)")]
[Produces("application/json")]
[Route("api/courses/{courseId:int}/lessons")]
public class LessonsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICourseAccess _access;
    private readonly ICurrentUser _current;
    private readonly IProgressService _progress;

    public LessonsController(AppDbContext db, ICourseAccess access, ICurrentUser current, IProgressService progress)
    {
        _db = db;
        _access = access;
        _current = current;
        _progress = progress;
    }

    /// <summary>Kursun bölümlerini sıra numarasına göre listeler (içerik hariç).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LessonSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<LessonSummaryDto>>> GetAll(int courseId)
    {
        var course = await FindVisibleCourse(courseId);
        if (course is null) return NotFound();

        var userId = _current.UserId;
        var lessons = await _db.Lessons.AsNoTracking()
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.OrderNo)
            .Select(l => new LessonSummaryDto(l.Id, l.Title, l.DurationMinutes, l.OrderNo, l.IsFreePreview,
                _db.LessonCompletions.Any(x => x.LessonId == l.Id && x.Enrollment.UserId == userId)))
            .ToListAsync();
        return Ok(lessons);
    }

    /// <summary>Bölümün tam içeriğini döner.</summary>
    /// <remarks>İçeriği yalnızca kursa kayıtlı öğrenciler, kursun eğitmeni ve Admin görebilir. Ücretsiz önizleme dersleri herkese açıktır.</remarks>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LessonDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonDto>> GetById(int courseId, int id)
    {
        var course = await FindVisibleCourse(courseId);
        if (course is null) return NotFound();

        var lesson = await _db.Lessons.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null) return NotFound();
        if (!lesson.IsFreePreview && !await _access.CanAccessContentAsync(course))
            return _current.IsAuthenticated ? Forbid() : Unauthorized();

        return Ok(ToDto(lesson));
    }

    /// <summary>Kursa yeni bölüm ekler (kursun eğitmeni veya Admin).</summary>
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [HttpPost]
    [ProducesResponseType(typeof(LessonDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonDto>> Create(int courseId, LessonUpsertRequest request)
    {
        var course = await _db.Courses.FindAsync(courseId);
        if (course is null) return NotFound();
        if (!await _access.CanManageAsync(course.InstructorId)) return Forbid();
        if (await OrderNoTaken(courseId, request.OrderNo, exceptLessonId: null))
            return OrderNoConflict();

        var lesson = new Lesson { CourseId = courseId };
        Apply(lesson, request);
        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();
        await _progress.RecalculateCourseAsync(courseId);

        return CreatedAtAction(nameof(GetById), new { courseId, id = lesson.Id }, ToDto(lesson));
    }

    /// <summary>Bölümü günceller (kursun eğitmeni veya Admin).</summary>
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LessonDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonDto>> Update(int courseId, int id, LessonUpsertRequest request)
    {
        var lesson = await _db.Lessons.Include(l => l.Course)
            .FirstOrDefaultAsync(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null) return NotFound();
        if (!await _access.CanManageAsync(lesson.Course.InstructorId)) return Forbid();
        if (await OrderNoTaken(courseId, request.OrderNo, exceptLessonId: id))
            return OrderNoConflict();

        Apply(lesson, request);
        await _db.SaveChangesAsync();
        return Ok(ToDto(lesson));
    }

    /// <summary>Bölümü siler (kursun eğitmeni veya Admin).</summary>
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int courseId, int id)
    {
        var lesson = await _db.Lessons.Include(l => l.Course)
            .FirstOrDefaultAsync(l => l.Id == id && l.CourseId == courseId);
        if (lesson is null) return NotFound();
        if (!await _access.CanManageAsync(lesson.Course.InstructorId)) return Forbid();

        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        await _progress.RecalculateCourseAsync(courseId);
        return NoContent();
    }

    // ---------- yardımcılar ----------

    private async Task<Course?> FindVisibleCourse(int courseId) =>
        await (await _access.VisibleCoursesAsync()).FirstOrDefaultAsync(c => c.Id == courseId);

    private Task<bool> OrderNoTaken(int courseId, int orderNo, int? exceptLessonId) =>
        _db.Lessons.AnyAsync(l => l.CourseId == courseId && l.OrderNo == orderNo && l.Id != exceptLessonId);

    private ActionResult OrderNoConflict()
    {
        ModelState.AddModelError(nameof(LessonUpsertRequest.OrderNo), "Bu sıra numarası kursta zaten kullanılıyor.");
        return ValidationProblem(ModelState);
    }

    private static void Apply(Lesson lesson, LessonUpsertRequest r)
    {
        lesson.Title = r.Title.Trim();
        lesson.Content = r.Content?.Trim() ?? string.Empty;
        lesson.VideoUrl = string.IsNullOrWhiteSpace(r.VideoUrl) ? null : r.VideoUrl.Trim();
        lesson.DurationMinutes = r.DurationMinutes;
        lesson.OrderNo = r.OrderNo;
        lesson.IsFreePreview = r.IsFreePreview;
    }

    private static LessonDto ToDto(Lesson l) =>
        new(l.Id, l.CourseId, l.Title, l.Content, l.VideoUrl, l.DurationMinutes, l.OrderNo, l.IsFreePreview);
}
