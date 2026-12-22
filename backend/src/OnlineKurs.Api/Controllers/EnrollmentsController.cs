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

    public EnrollmentsController(AppDbContext db, ICurrentUser current, ICourseAccess access)
    {
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Öğrenciyi yayınlanmış bir kursa kaydeder.</summary>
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
        var courseExists = await _db.Courses.AnyAsync(c => c.Id == request.CourseId && c.IsPublished);
        if (!courseExists) return NotFound();

        var userId = _current.UserId;
        if (await _db.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == request.CourseId))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu kursa zaten kayıtlısınız.");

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

    /// <summary>Kayıttaki ilerleme yüzdesini günceller (yalnızca kaydın sahibi öğrenci).</summary>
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

        enrollment.ProgressPercent = request.ProgressPercent;
        await _db.SaveChangesAsync();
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

    private static readonly Expression<Func<Enrollment, MyEnrollmentDto>> ToMyDto = e => new MyEnrollmentDto(
        e.Id, e.CourseId, e.Course.Title, e.Course.Category,
        e.Course.Instructor.User.FullName, e.Course.Lessons.Count,
        e.ProgressPercent, e.EnrolledAt);
}
