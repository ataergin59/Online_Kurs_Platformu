using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Kurs bitirme sınavı.</summary>
[ApiController]
[Tags("9. Sınav ve Sertifika")]
[Produces("application/json")]
[Route("api/courses/{courseId:int}/quiz")]
public class QuizController : ControllerBase
{
    /// <summary>Sertifika için gereken en düşük puan.</summary>
    public const int PassScore = 70;

    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ICourseAccess _access;

    public QuizController(AppDbContext db, ICurrentUser current, ICourseAccess access)
    {
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Sınav sorularını döner (doğru cevaplar olmadan).</summary>
    /// <remarks>Yalnızca kursa kayıtlı ve bütün bölümleri tamamlamış öğrenci görebilir.</remarks>
    [HttpGet]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(QuizDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuizDto>> Get(int courseId)
    {
        var (questions, title, error) = await LoadForStudentAsync(courseId);
        if (error is not null) return error;
        return Ok(new QuizDto(courseId, title!, PassScore,
            questions.Select(q => new QuizQuestionDto(q.Id, q.Text, Options(q))).ToList()));
    }

    /// <summary>Sınavı değerlendirir; 70 ve üzeri puanda sertifika oluşturur.</summary>
    /// <remarks>Sınava istenildiği kadar tekrar girilebilir. Boş bırakılan soru yanlış sayılır.</remarks>
    [HttpPost("attempts")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(QuizResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuizResultDto>> Submit(int courseId, QuizAttemptRequest request)
    {
        var (questions, _, error) = await LoadForStudentAsync(courseId);
        if (error is not null) return error;

        var answers = request.Answers.Where(a => a is not null).GroupBy(a => a.QuestionId).ToDictionary(g => g.Key, g => g.Last().OptionIndex);
        var wrong = questions
            .Where(q => !answers.TryGetValue(q.Id, out var given) || given != q.CorrectIndex)
            .Select(q => q.Id).ToList();
        var correct = questions.Count - wrong.Count;
        var score = correct * 100 / questions.Count;
        var passed = score >= PassScore;

        var userId = _current.UserId;
        var certificate = await _db.Certificates.FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == courseId);
        if (passed)
        {
            if (certificate is null)
            {
                certificate = new Certificate
                {
                    UserId = userId, CourseId = courseId, Score = score,
                    Code = Certificate.NewCode()
                };
                _db.Certificates.Add(certificate);
            }
            else certificate.Score = Math.Max(certificate.Score, score);
            await _db.SaveChangesAsync();
        }

        return Ok(new QuizResultDto(score, passed, correct, questions.Count, wrong, certificate?.Code));
    }

    /// <summary>Soruları doğru cevaplarıyla listeler (kursun eğitmeni veya Admin).</summary>
    [HttpGet("questions")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(IEnumerable<QuizQuestionManageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<QuizQuestionManageDto>>> GetQuestions(int courseId)
    {
        if (await CheckManageAsync(courseId) is { } error) return error;
        var questions = await QuestionsOf(courseId).ToListAsync();
        return Ok(questions.Select(ToManageDto));
    }

    /// <summary>Sınava soru ekler (kursun eğitmeni veya Admin).</summary>
    [HttpPost("questions")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(QuizQuestionManageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuizQuestionManageDto>> AddQuestion(int courseId, QuizQuestionRequest request)
    {
        if (await CheckManageAsync(courseId) is { } error) return error;
        var question = new QuizQuestion
        {
            CourseId = courseId,
            Text = request.Text.Trim(),
            OptionA = request.Options[0].Trim(),
            OptionB = request.Options[1].Trim(),
            OptionC = request.Options[2].Trim(),
            OptionD = request.Options[3].Trim(),
            CorrectIndex = request.CorrectIndex
        };
        _db.QuizQuestions.Add(question);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetQuestions), new { courseId }, ToManageDto(question));
    }

    /// <summary>Sınavdan soru siler (kursun eğitmeni veya Admin).</summary>
    [HttpDelete("questions/{id:int}")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQuestion(int courseId, int id)
    {
        if (await CheckManageAsync(courseId) is { } error) return error;
        var question = await _db.QuizQuestions.FirstOrDefaultAsync(q => q.Id == id && q.CourseId == courseId);
        if (question is null) return NotFound();
        _db.QuizQuestions.Remove(question);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- yardımcılar ----------

    private async Task<(List<QuizQuestion> Questions, string? Title, ActionResult? Error)> LoadForStudentAsync(int courseId)
    {
        var none = new List<QuizQuestion>();
        var title = await _db.Courses.Where(c => c.Id == courseId && c.IsPublished).Select(c => c.Title).FirstOrDefaultAsync();
        if (title is null) return (none, null, NotFound());

        var userId = _current.UserId;
        var progress = await _db.Enrollments.Where(e => e.UserId == userId && e.CourseId == courseId)
            .Select(e => (int?)e.ProgressPercent).FirstOrDefaultAsync();
        if (progress is null) return (none, title, Forbid());
        if (progress < 100)
            return (none, title, Problem(statusCode: StatusCodes.Status403Forbidden, title: "Sınava girmek için bütün bölümleri tamamlamalısınız."));

        var questions = await QuestionsOf(courseId).ToListAsync();
        return questions.Count == 0
            ? (none, title, Problem(statusCode: StatusCodes.Status404NotFound, title: "Bu kursun sınavı henüz hazırlanmadı."))
            : (questions, title, null);
    }

    private async Task<ActionResult?> CheckManageAsync(int courseId)
    {
        var instructorId = await _db.Courses.Where(c => c.Id == courseId).Select(c => (int?)c.InstructorId).FirstOrDefaultAsync();
        if (instructorId is null) return NotFound();
        return await _access.CanManageAsync(instructorId.Value) ? null : Forbid();
    }

    private IQueryable<QuizQuestion> QuestionsOf(int courseId) =>
        _db.QuizQuestions.AsNoTracking().Where(q => q.CourseId == courseId).OrderBy(q => q.Id);

    private static string[] Options(QuizQuestion q) => new[] { q.OptionA, q.OptionB, q.OptionC, q.OptionD };

    private static QuizQuestionManageDto ToManageDto(QuizQuestion q) => new(q.Id, q.Text, Options(q), q.CorrectIndex);
}
