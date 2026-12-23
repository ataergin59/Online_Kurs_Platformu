using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

[ApiController]
[Tags("2. Kurslar")]
[Produces("application/json")]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly ICourseAccess _access;

    public CoursesController(AppDbContext db, ICurrentUser current, ICourseAccess access)
    {
        _db = db;
        _current = current;
        _access = access;
    }

    /// <summary>Kursları arama, filtre ve sıralama seçenekleriyle sayfalı olarak listeler.</summary>
    /// <remarks>Yayınlanmamış kursları yalnızca Admin ve kursun sahibi olan eğitmen görebilir.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CourseListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<CourseListItemDto>>> GetAll([FromQuery] CourseQuery query)
    {
        var courses = ApplyFilters(await _access.VisibleCoursesAsync(), query);

        var total = await courses.CountAsync();
        var items = await ApplySort(courses, query.Sort)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(CourseListItemDto.FromCourse)
            .ToListAsync();

        return Ok(new PagedResult<CourseListItemDto>(items, query.Page, query.PageSize, total));
    }

    /// <summary>Görünür kurslarda kullanılan kategorileri döner (filtre menüsü için).</summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        var categories = await (await _access.VisibleCoursesAsync())
            .Select(c => c.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        return Ok(categories);
    }

    /// <summary>Kurs detayını ve bölüm listesini döner.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDetailDto>> GetById(int id)
    {
        var userId = _current.UserId;
        var dto = await (await _access.VisibleCoursesAsync())
            .Where(c => c.Id == id)
            .Select(c => new CourseDetailDto(
                c.Id, c.Title, c.Description, c.Category, c.Level, c.Price, c.IsPublished,
                c.InstructorId, c.Instructor.User.FullName, c.Enrollments.Count,
                c.CreatedAt, c.UpdatedAt,
                c.Reviews.Average(r => (double?)r.Rating), c.Reviews.Count, c.QuizQuestions.Any(),
                c.Enrollments.Any(e => e.UserId == userId),
                c.Enrollments.Where(e => e.UserId == userId).Select(e => (int?)e.Id).FirstOrDefault(),
                c.Enrollments.Where(e => e.UserId == userId).Select(e => e.ProgressPercent).FirstOrDefault(),
                _db.OrderItems.Any(i => i.CourseId == c.Id && i.Order.UserId == userId),
                _db.CartItems.Any(i => i.CourseId == c.Id && i.UserId == userId),
                _db.Favorites.Any(f => f.CourseId == c.Id && f.UserId == userId),
                _db.Certificates.Where(x => x.CourseId == c.Id && x.UserId == userId).Select(x => x.Code).FirstOrDefault(),
                c.Lessons.OrderBy(l => l.OrderNo)
                    .Select(l => new LessonSummaryDto(l.Id, l.Title, l.DurationMinutes, l.OrderNo, l.IsFreePreview,
                        _db.LessonCompletions.Any(x => x.LessonId == l.Id && x.Enrollment.UserId == userId)))
                    .ToList()))
            .FirstOrDefaultAsync();

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Yeni kurs oluşturur (Eğitmen veya Admin).</summary>
    [HttpPost]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<CourseDetailDto>> Create(CourseUpsertRequest request)
    {
        int instructorId;
        if (_current.IsAdmin)
        {
            if (request.InstructorId is null)
                return ValidationError(nameof(request.InstructorId), "Admin kurs oluştururken eğitmen seçmelidir.");
            if (!await _db.Instructors.AnyAsync(i => i.Id == request.InstructorId))
                return ValidationError(nameof(request.InstructorId), "Seçilen eğitmen bulunamadı.");
            instructorId = request.InstructorId.Value;
        }
        else
        {
            var own = await _current.GetInstructorIdAsync();
            if (own is null) return Forbid();
            instructorId = own.Value;
        }

        var course = new Course { InstructorId = instructorId };
        Apply(course, request);
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        var created = await GetById(course.Id);
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, (created.Result as OkObjectResult)?.Value);
    }

    /// <summary>Kursu günceller (kursun sahibi eğitmen veya Admin).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDetailDto>> Update(int id, CourseUpsertRequest request)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null) return NotFound();
        if (!await _access.CanManageAsync(course.InstructorId)) return Forbid();

        if (_current.IsAdmin && request.InstructorId is not null && request.InstructorId != course.InstructorId)
        {
            if (!await _db.Instructors.AnyAsync(i => i.Id == request.InstructorId))
                return ValidationError(nameof(request.InstructorId), "Seçilen eğitmen bulunamadı.");
            course.InstructorId = request.InstructorId.Value;
        }

        Apply(course, request);
        course.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await GetById(id);
    }

    /// <summary>Kursu siler (kursun sahibi eğitmen veya Admin).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null) return NotFound();
        if (!await _access.CanManageAsync(course.InstructorId)) return Forbid();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- yardımcılar ----------

    private static IQueryable<Course> ApplyFilters(IQueryable<Course> q, CourseQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            // LIKE joker karakterleri kaçışlanır; değer EF Core tarafından parametre olarak gönderilir.
            // ILIKE Türkçe I/ı ve İ/i eşleşmesini bilmediği için bu harfler iki tarafta da "i" yapılır.
            var term = "%" + EscapeLike(query.Search.Trim()).Replace("İ", "i").Replace("I", "i").Replace("ı", "i") + "%";
            q = q.Where(c => EF.Functions.ILike(c.Title.Replace("İ", "i").Replace("I", "i").Replace("ı", "i"), term, "\\") ||
                             EF.Functions.ILike(c.Description.Replace("İ", "i").Replace("I", "i").Replace("ı", "i"), term, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var category = query.Category.Trim().ToLower();
            q = q.Where(c => c.Category.ToLower() == category);
        }
        if (query.Level is not null) q = q.Where(c => c.Level == query.Level);
        if (query.InstructorId is not null) q = q.Where(c => c.InstructorId == query.InstructorId);
        if (query.MinPrice is not null) q = q.Where(c => c.Price >= query.MinPrice);
        if (query.MaxPrice is not null) q = q.Where(c => c.Price <= query.MaxPrice);
        return q;
    }

    private static IQueryable<Course> ApplySort(IQueryable<Course> q, string sort) => sort switch
    {
        "oldest" => q.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id),
        "title" => q.OrderBy(c => c.Title).ThenBy(c => c.Id),
        "price_asc" => q.OrderBy(c => c.Price).ThenBy(c => c.Id),
        "price_desc" => q.OrderByDescending(c => c.Price).ThenBy(c => c.Id),
        "rating" => q.OrderByDescending(c => c.Reviews.Average(r => (double?)r.Rating) ?? 0).ThenByDescending(c => c.Reviews.Count).ThenBy(c => c.Id),
        "popular" => q.OrderByDescending(c => c.Enrollments.Count).ThenBy(c => c.Id),
        _ => q.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id)
    };

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static void Apply(Course course, CourseUpsertRequest r)
    {
        course.Title = r.Title.Trim();
        course.Description = r.Description?.Trim() ?? string.Empty;
        course.Category = r.Category.Trim();
        course.Level = r.Level;
        course.Price = r.Price;
        course.IsPublished = r.IsPublished;
    }

    private ActionResult ValidationError(string field, string message)
    {
        ModelState.AddModelError(field, message);
        return ValidationProblem(ModelState);
    }
}
