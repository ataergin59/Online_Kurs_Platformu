using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Extensions;

namespace OnlineKurs.Api.Services;

/// <summary>İstek yapan kullanıcının kimlik, rol ve eğitmen bilgisini sağlar.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    int UserId { get; }
    bool IsAdmin { get; }
    bool IsInstructor { get; }
    bool IsStudent { get; }
    /// <summary>Kullanıcı eğitmense eğitmen profilinin Id değeri, değilse null.</summary>
    Task<int?> GetInstructorIdAsync();
}

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;
    private readonly AppDbContext _db;
    private int? _instructorId;
    private bool _instructorLoaded;

    public CurrentUser(IHttpContextAccessor accessor, AppDbContext db)
    {
        _accessor = accessor;
        _db = db;
    }

    private System.Security.Claims.ClaimsPrincipal? Principal => _accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;
    public int UserId => Principal?.GetUserId() ?? 0;
    public bool IsAdmin => Principal?.IsInRole(Roles.Admin) == true;
    public bool IsInstructor => Principal?.IsInRole(Roles.Instructor) == true;
    public bool IsStudent => Principal?.IsInRole(Roles.Student) == true;

    public async Task<int?> GetInstructorIdAsync()
    {
        if (!_instructorLoaded)
        {
            _instructorId = IsInstructor
                ? await _db.Instructors.Where(i => i.UserId == UserId).Select(i => (int?)i.Id).FirstOrDefaultAsync()
                : null;
            _instructorLoaded = true;
        }
        return _instructorId;
    }
}
