using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Dtos;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Extensions;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Api.Controllers;

[ApiController]
[Tags("1. Kimlik Doğrulama")]
[Produces("application/json")]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ILoginThrottle _throttle;

    public AuthController(AppDbContext db, IPasswordHasher hasher, ITokenService tokens, ILoginThrottle throttle)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
        _throttle = throttle;
    }

    /// <summary>Yeni öğrenci veya eğitmen hesabı oluşturur.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Bu e-posta adresi zaten kayıtlı.");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            Role = request.Role
        };
        if (user.Role == Roles.Instructor)
            user.InstructorProfile = new Instructor { Title = "Eğitmen" };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Me), null, BuildResponse(user));
    }

    /// <summary>E-posta ve şifre ile giriş yapar, JWT döner.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (_throttle.RetryAfter(email) is { } wait) return TooManyAttempts(wait);

        var user = await _db.Users.Include(u => u.InstructorProfile).FirstOrDefaultAsync(u => u.Email == email);

        // Kullanıcı yok / şifre yanlış durumları için aynı mesaj (kullanıcı adı tahminini zorlaştırır).
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            _throttle.RecordFailure(email);
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "E-posta veya şifre hatalı.");
        }
        _throttle.Reset(email);

        return Ok(BuildResponse(user));
    }

    /// <summary>Giriş yapmış kullanıcının bilgilerini döner.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = User.GetUserId();
        var user = await _db.Users.AsNoTracking().Include(u => u.InstructorProfile)
            .FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return Unauthorized();
        return Ok(ToDto(user));
    }

    /// <summary>Oturumdaki kullanıcının şifresini değiştirir.</summary>
    /// <remarks>Mevcut şifre yanlışsa 400 döner. Hatalı denemeler girişle aynı sınıra tabidir.</remarks>
    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user is null) return Unauthorized();
        if (_throttle.RetryAfter(user.Email) is { } wait) return TooManyAttempts(wait);

        if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            _throttle.RecordFailure(user.Email);
            ModelState.AddModelError(nameof(request.CurrentPassword), "Mevcut şifre hatalı.");
            return ValidationProblem(ModelState);
        }
        _throttle.Reset(user.Email);
        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private ObjectResult TooManyAttempts(TimeSpan wait)
    {
        Response.Headers.RetryAfter = ((int)Math.Ceiling(wait.TotalSeconds)).ToString();
        return Problem(statusCode: StatusCodes.Status429TooManyRequests,
            title: $"Çok fazla hatalı deneme yapıldı. {(int)Math.Ceiling(wait.TotalMinutes)} dakika sonra yeniden deneyin.");
    }

    private AuthResponse BuildResponse(User user)
    {
        var (token, expires) = _tokens.CreateToken(user);
        return new AuthResponse(token, expires, ToDto(user));
    }

    private static UserDto ToDto(User u) => new(u.Id, u.FullName, u.Email, u.Role, u.InstructorProfile?.Id);
}
