using Microsoft.EntityFrameworkCore;
using OnlineKurs.Api.Data;

namespace OnlineKurs.Api.Services;

/// <summary>Kurs ilerlemesini tamamlanan bölümlerden hesaplar.</summary>
public interface IProgressService
{
    /// <summary>Kurstaki bütün kayıtların yüzdesini yeniden hesaplar (bölüm eklenince/silinince).</summary>
    Task RecalculateCourseAsync(int courseId);

    /// <summary>Tek bir kaydın yüzdesini yeniden hesaplar.</summary>
    Task RecalculateEnrollmentAsync(int enrollmentId);
}

public class ProgressService : IProgressService
{
    private readonly AppDbContext _db;

    public ProgressService(AppDbContext db) => _db = db;

    public static int Percent(int completed, int total) => total == 0 ? 0 : Math.Min(completed, total) * 100 / total;

    public Task RecalculateCourseAsync(int courseId) => RecalculateAsync(courseId, null);

    public async Task RecalculateEnrollmentAsync(int enrollmentId)
    {
        var courseId = await _db.Enrollments.Where(e => e.Id == enrollmentId).Select(e => e.CourseId).FirstAsync();
        await RecalculateAsync(courseId, enrollmentId);
    }

    private async Task RecalculateAsync(int courseId, int? enrollmentId)
    {
        var total = await _db.Lessons.CountAsync(l => l.CourseId == courseId);
        var rows = await _db.Enrollments
            .Where(e => e.CourseId == courseId && (enrollmentId == null || e.Id == enrollmentId))
            .Select(e => new
            {
                Enrollment = e,
                Completed = _db.LessonCompletions.Count(c => c.EnrollmentId == e.Id && c.Lesson.CourseId == courseId)
            })
            .ToListAsync();

        foreach (var row in rows)
            row.Enrollment.ProgressPercent = Percent(row.Completed, total);
        await _db.SaveChangesAsync();
    }
}
