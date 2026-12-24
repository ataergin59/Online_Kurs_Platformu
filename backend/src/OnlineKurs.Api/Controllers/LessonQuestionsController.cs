using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Ders altındaki sorular ve eğitmen yanıtları.</summary>
[ApiController]
[Tags("3. Bölümler (Dersler)")]
[Produces("application/json")]
[Route("api/courses/{courseId:int}/lessons/{lessonId:int}/questions")]
[Authorize]
public class LessonQuestionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ICourseAccess _access;

    public LessonQuestionsController(AppDbContext db, ICurrentUser current, ICourseAccess access)
    {
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Dersin sorularını yeniden eskiye listeler (kayıtlı öğrenci, kursun eğitmeni, Admin).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LessonQuestionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<LessonQuestionDto>>> GetAll(int courseId, int lessonId)
    {
        var course = await FindCourseAsync(courseId, lessonId);
        if (course is null) return NotFound();
        if (!await _access.CanAccessContentAsync(course)) return Forbid();

        return Ok(await _db.LessonQuestions.AsNoTracking()
            .Where(q => q.LessonId == lessonId)
            .OrderByDescending(q => q.CreatedAt).ThenByDescending(q => q.Id)
            .Select(ToDto)
            .ToListAsync());
    }

    /// <summary>Derse soru ekler (yalnızca kursa kayıtlı öğrenci).</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(LessonQuestionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonQuestionDto>> Ask(int courseId, int lessonId, AskQuestionRequest request)
    {
        var course = await FindCourseAsync(courseId, lessonId);
        if (course is null) return NotFound();
        if (!await _access.CanAccessContentAsync(course)) return Forbid();

        var question = new LessonQuestion { LessonId = lessonId, UserId = _current.UserId, Text = request.Text.Trim() };
        _db.LessonQuestions.Add(question);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { courseId, lessonId }, await GetDtoAsync(question.Id));
    }

    /// <summary>Soruyu yanıtlar veya var olan yanıtı değiştirir (kursun eğitmeni veya Admin).</summary>
    [HttpPut("{id:int}/answer")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(LessonQuestionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LessonQuestionDto>> Answer(int courseId, int lessonId, int id, AnswerQuestionRequest request)
    {
        var course = await FindCourseAsync(courseId, lessonId);
        if (course is null) return NotFound();
        if (!await _access.CanManageAsync(course.InstructorId)) return Forbid();
        var question = await _db.LessonQuestions.FirstOrDefaultAsync(q => q.Id == id && q.LessonId == lessonId);
        if (question is null) return NotFound();

        question.Answer = request.Text.Trim();
        question.AnsweredAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(await GetDtoAsync(id));
    }

    /// <summary>Soruyu siler (soran öğrenci, kursun eğitmeni veya Admin).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int courseId, int lessonId, int id)
    {
        var course = await FindCourseAsync(courseId, lessonId);
        if (course is null) return NotFound();
        var question = await _db.LessonQuestions.FirstOrDefaultAsync(q => q.Id == id && q.LessonId == lessonId);
        if (question is null) return NotFound();
        if (question.UserId != _current.UserId && !await _access.CanManageAsync(course.InstructorId)) return Forbid();

        _db.LessonQuestions.Remove(question);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Ders gerçekten bu kursa aitse ve kullanıcı kursu görebiliyorsa kursu döner.</summary>
    private async Task<Course?> FindCourseAsync(int courseId, int lessonId) =>
        await (await _access.VisibleCoursesAsync()).FirstOrDefaultAsync(c => c.Id == courseId && c.Lessons.Any(l => l.Id == lessonId));

    private Task<LessonQuestionDto> GetDtoAsync(int id) =>
        _db.LessonQuestions.AsNoTracking().Where(q => q.Id == id).Select(ToDto).FirstAsync();

    private static readonly Expression<Func<LessonQuestion, LessonQuestionDto>> ToDto = q =>
        new LessonQuestionDto(q.Id, q.UserId, q.User.FullName, q.Text, q.CreatedAt, q.Answer, q.AnsweredAt);
}
