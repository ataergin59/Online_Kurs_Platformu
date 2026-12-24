using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

/// <summary>Kurs bitirme sertifikaları.</summary>
[ApiController]
[Tags("9. Sınav ve Sertifika")]
[Produces("application/json")]
[Route("api/certificates")]
public class CertificatesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public CertificatesController(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    /// <summary>Öğrencinin kazandığı sertifikaları listeler.</summary>
    [HttpGet("me")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(IEnumerable<CertificateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<CertificateDto>>> GetMine()
    {
        var userId = _current.UserId;
        return Ok(await _db.Certificates.AsNoTracking().Where(c => c.UserId == userId)
            .OrderByDescending(c => c.IssuedAt).Select(ToDto).ToListAsync());
    }

    /// <summary>Sertifikayı koduyla doğrular (herkese açık).</summary>
    [HttpGet("{code}")]
    [ProducesResponseType(typeof(CertificateDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CertificateDto>> GetByCode(string code)
    {
        var normalized = code.Trim().ToUpperInvariant();
        var dto = await _db.Certificates.AsNoTracking().Where(c => c.Code == normalized).Select(ToDto).FirstOrDefaultAsync();
        return dto is null ? NotFound() : Ok(dto);
    }

    private static readonly Expression<Func<Certificate, CertificateDto>> ToDto = c => new CertificateDto(
        c.Code, c.User.FullName, c.CourseId, c.Course.Title, c.Course.Instructor.User.FullName,
        c.Course.Lessons.Sum(l => l.DurationMinutes), c.Score, c.IssuedAt, c.Course.Category);
}
