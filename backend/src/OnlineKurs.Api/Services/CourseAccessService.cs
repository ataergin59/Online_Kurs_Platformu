using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Entities;

namespace OnlineKurs.Api.Services;

/// <summary>Kursların kim tarafından görülebileceği ve yönetilebileceği kuralları.</summary>
public interface ICourseAccess
{
    /// <summary>Kullanıcının görebileceği kurslar: Admin hepsini, eğitmen yayınlanmış + kendi kurslarını, diğerleri yayınlanmışları.</summary>
    Task<IQueryable<Course>> VisibleCoursesAsync();

    /// <summary>Kullanıcı Admin ise ya da kursun sahibi eğitmense true.</summary>
    Task<bool> CanManageAsync(int courseInstructorId);

    /// <summary>Kullanıcı kursu yönetebiliyor ya da kursa kayıtlıysa true (ders içeriğine erişim).</summary>
    Task<bool> CanAccessContentAsync(Course course);
}

public class CourseAccessService : ICourseAccess
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _current;

    public CourseAccessService(AppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public async Task<IQueryable<Course>> VisibleCoursesAsync()
    {
        var q = _db.Courses.AsNoTracking();
        if (_current.IsAdmin) return q;

        var instructorId = await _current.GetInstructorIdAsync();
        return instructorId is null
            ? q.Where(c => c.IsPublished)
            : q.Where(c => c.IsPublished || c.InstructorId == instructorId);
    }

    public async Task<bool> CanManageAsync(int courseInstructorId) =>
        _current.IsAdmin || (await _current.GetInstructorIdAsync()) == courseInstructorId;

    public async Task<bool> CanAccessContentAsync(Course course)
    {
        if (!_current.IsAuthenticated) return false;
        if (await CanManageAsync(course.InstructorId)) return true;
        var userId = _current.UserId;
        return await _db.Enrollments.AnyAsync(e => e.CourseId == course.Id && e.UserId == userId);
    }
}
