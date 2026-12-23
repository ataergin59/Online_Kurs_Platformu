using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Öğrencilerin kurslara kayıt işlemleri.</summary>
[ApiController]
[Tags("4. Kayıtlar")]
[Produces("application/json")]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ICourseAccess _access;
    private readonly IProgressService _progress;

    public EnrollmentsController(AppDbContext db, ICurrentUser current, ICourseAccess access, IProgressService progress)
    {
        _progress = progress;
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Öğrenciyi yayınlanmış ücretsiz bir kursa kaydeder.</summary>
    /// <remarks>Ücretli kurslara sepetten satın alınarak kayıt olunur; daha önce satın alınmış kursa yeniden kayıt ücretsizdir.</remarks>
    [HttpPost]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(MyEnrollmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MyEnrollmentDto>> Enroll(EnrollRequest request)
    {
        var price = await _db.Courses.Where(c => c.Id == request.CourseId && c.IsPublished)
            .Select(c => (decimal?)c.Price).FirstOrDefaultAsync();
        if (price is null) return NotFound();

        var userId = _current.UserId;
        if (await _db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == request.CourseId))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu kursa zaten kayıtlısınız.");
        if (price > 0 && !await _db.OrderItems.AnyAsync(i => i.CourseId == request.CourseId && i.Order.UserId == userId))
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Bu kurs ücretli. Sepete ekleyip satın alarak kayıt olabilirsiniz.");

        var enrollment = new Enrollment { UserId = userId, CourseId = request.CourseId };
        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        var dto = await MyEnrollments().Where(e => e.Id == enrollment.Id).Select(ToMyDto).FirstAsync();
        return CreatedAtAction(nameof(GetMine), null, dto);
    }

    /// <summary>Giriş yapmış öğrencinin kayıtlı olduğu kursları listeler.</summary>
    [HttpGet("me")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(IEnumerable<MyEnrollmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<MyEnrollmentDto>>> GetMine()
    {
        var list = await MyEnrollments().OrderByDescending(e => e.EnrolledAt).Select(ToMyDto).ToListAsync();
        return Ok(list);
    }

    /// <summary>Bir bölümü tamamlandı olarak işaretler veya işareti kaldırır (yalnızca kaydın sahibi öğrenci).</summary>
    /// <remarks>İlerleme yüzdesi tamamlanan bölümlerden yeniden hesaplanır.</remarks>
    [HttpPatch("{id:int}/progress")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(MyEnrollmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MyEnrollmentDto>> UpdateProgress(int id, UpdateProgressRequest request)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();
        if (enrollment.UserId != _current.UserId) return Forbid();

        if (!await _db.Lessons.AnyAsync(l => l.Id == request.LessonId && l.CourseId == enrollment.CourseId)) return NotFound();

        var completion = await _db.LessonCompletions
            .FirstOrDefaultAsync(c => c.EnrollmentId == id && c.LessonId == request.LessonId);
        if (request.Completed && completion is null)
            _db.LessonCompletions.Add(new LessonCompletion { EnrollmentId = id, LessonId = request.LessonId });
        else if (!request.Completed && completion is not null)
            _db.LessonCompletions.Remove(completion);
        await _db.SaveChangesAsync();
        await _progress.RecalculateEnrollmentAsync(id);

        return Ok(await MyEnrollments().Where(e => e.Id == id).Select(ToMyDto).FirstAsync());
    }

    /// <summary>Kaydı siler. Öğrenci kendi kaydını, Admin herhangi bir kaydı silebilir.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();
        if (!_current.IsAdmin && enrollment.UserId != _current.UserId) return Forbid();

        _db.Enrollments.Remove(enrollment);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Kursa kayıtlı öğrencileri listeler (kursun eğitmeni veya Admin).</summary>
    [HttpGet("~/api/courses/{courseId:int}/students")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(IEnumerable<CourseStudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<CourseStudentDto>>> GetCourseStudents(int courseId)
    {
        var instructorId = await _db.Courses.Where(c => c.Id == courseId)
            .Select(c => (int?)c.InstructorId).FirstOrDefaultAsync();
        if (instructorId is null) return NotFound();
        if (!await _access.CanManageAsync(instructorId.Value)) return Forbid();

        var students = await _db.Enrollments.AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .OrderBy(e => e.User.FullName)
            .Select(e => new CourseStudentDto(e.Id, e.UserId, e.User.FullName, e.User.Email, e.ProgressPercent, e.EnrolledAt))
            .ToListAsync();
        return Ok(students);
    }

    /// <summary>Giriş yapmış öğrencinin kayıtları (filtre/sıralama projeksiyondan önce uygulanmalı).</summary>
    private IQueryable<Enrollment> MyEnrollments()
    {
        var userId = _current.UserId;
        return _db.Enrollments.AsNoTracking().Where(e => e.UserId == userId);
    }

    private Expression<Func<Enrollment, MyEnrollmentDto>> ToMyDto => e => new MyEnrollmentDto(
        e.Id, e.CourseId, e.Course.Title, e.Course.Category,
        e.Course.Instructor.User.FullName, e.Course.Lessons.Count, e.Completions.Count,
        e.ProgressPercent,
        // Kaldığı yer: sıradaki tamamlanmamış ilk bölüm.
        e.Course.Lessons.Where(l => !e.Completions.Any(c => c.LessonId == l.Id)).OrderBy(l => l.OrderNo).Select(l => (int?)l.Id).FirstOrDefault(),
        e.Course.Lessons.Where(l => !e.Completions.Any(c => c.LessonId == l.Id)).OrderBy(l => l.OrderNo).Select(l => l.Title).FirstOrDefault(),
        e.Course.QuizQuestions.Any(),
        _db.Certificates.Where(c => c.CourseId == e.CourseId && c.UserId == e.UserId).Select(c => c.Code).FirstOrDefault(),
        e.EnrolledAt);
}
