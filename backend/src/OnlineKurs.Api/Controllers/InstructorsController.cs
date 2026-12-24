using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Eğitmen profilleri.</summary>
[ApiController]
[Tags("5. Eğitmenler")]
[Produces("application/json")]
[Route("api/instructors")]
public class InstructorsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public InstructorsController(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    /// <summary>Eğitmenleri listeler; isteğe bağlı olarak ada veya uzmanlığa göre arar.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<InstructorListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<InstructorListItemDto>>> GetAll(
        [FromQuery, System.ComponentModel.DataAnnotations.StringLength(100)] string? search)
    {
        var q = _db.Instructors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = "%" + search.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")
                .Replace("İ", "i").Replace("I", "i").Replace("ı", "i") + "%"; // Türkçe I/ı ve İ/i farkı gözetilmez
            q = q.Where(i => EF.Functions.ILike(i.User.FullName.Replace("İ", "i").Replace("I", "i").Replace("ı", "i"), term, "\\") ||
                             EF.Functions.ILike(i.Expertise.Replace("İ", "i").Replace("I", "i").Replace("ı", "i"), term, "\\"));
        }

        var list = await q
            .OrderBy(i => i.User.FullName)
            .Select(i => new InstructorListItemDto(
                i.Id, i.User.FullName, i.Title, i.Expertise, i.Courses.Count(c => c.IsPublished)))
            .ToListAsync();
        return Ok(list);
    }

    /// <summary>Eğitmen profilini ve yayınlanmış kurslarını döner.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InstructorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InstructorDetailDto>> GetById(int id)
    {
        var dto = await _db.Instructors.AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new InstructorDetailDto(
                i.Id, i.User.FullName, i.Title, i.Bio, i.Expertise,
                i.Courses.Where(c => c.IsPublished)
                    .OrderByDescending(c => c.CreatedAt)
                    .AsQueryable().Select(CourseListItemDto.FromCourse)
                    .ToList()))
            .FirstOrDefaultAsync();

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Giriş yapmış eğitmenin kendi profil bilgilerini günceller.</summary>
    [HttpPut("me")]
    [Authorize(Roles = Roles.Instructor)]
    [ProducesResponseType(typeof(InstructorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InstructorDetailDto>> UpdateMe(InstructorProfileRequest request)
    {
        var userId = _current.UserId;
        var instructor = await _db.Instructors.FirstOrDefaultAsync(i => i.UserId == userId);
        if (instructor is null) return NotFound();

        instructor.Title = request.Title.Trim();
        instructor.Bio = request.Bio?.Trim() ?? string.Empty;
        instructor.Expertise = request.Expertise?.Trim() ?? string.Empty;
        await _db.SaveChangesAsync();

        return await GetById(instructor.Id);
    }

    /// <summary>Oturumdaki eğitmenin özeti: öğrenci sayısı, tamamlama oranı, gelir ve cevap bekleyen sorular.</summary>
    [HttpGet("me/summary")]
    [Authorize(Roles = Roles.Instructor)]
    [ProducesResponseType(typeof(InstructorSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InstructorSummaryDto>> GetSummary()
    {
        var instructorId = await _current.GetInstructorIdAsync();
        if (instructorId is null) return NotFound();

        var enrollments = _db.Enrollments.Where(e => e.Course.InstructorId == instructorId);
        var total = await enrollments.CountAsync();
        var completed = await enrollments.CountAsync(e => e.ProgressPercent == 100);
        var students = await enrollments.Select(e => e.UserId).Distinct().CountAsync();
        var revenue = await _db.OrderItems.Where(i => i.Course != null && i.Course.InstructorId == instructorId).SumAsync(i => i.Price);
        var pending = await _db.LessonQuestions.AsNoTracking()
            .Where(q => q.Answer == null && q.Lesson.Course.InstructorId == instructorId)
            .OrderBy(q => q.CreatedAt)
            .Select(q => new PendingQuestionDto(q.Id, q.Lesson.CourseId, q.Lesson.Course.Title, q.Lesson.Course.Category,
                q.LessonId, q.Lesson.Title, q.User.FullName, q.Text, q.CreatedAt))
            .ToListAsync();

        return Ok(new InstructorSummaryDto(students, total, ProgressService.Percent(completed, total), revenue, pending));
    }
}
