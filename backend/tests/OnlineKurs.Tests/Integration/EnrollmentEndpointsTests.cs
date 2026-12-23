using System.Net;
using System.Net.Http.Json;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Integration;

public class EnrollmentEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public EnrollmentEndpointsTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Kayit_DersIcerigiKayittanOnce403_Sonra200_TekrarKayit409()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (courseId, lessonId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var lessonUrl = $"/api/courses/{courseId}/lessons/{lessonId}";

        var before = await student.GetAsync(lessonUrl);
        var enroll = await student.PostAsJsonAsync("/api/enrollments", new { courseId });
        var after = await student.GetAsync(lessonUrl);
        var again = await student.PostAsJsonAsync("/api/enrollments", new { courseId });

        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        Assert.Equal(HttpStatusCode.Created, enroll.StatusCode);
        Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.Contains("Gizli ders içeriği", await after.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Ilerleme_BolumTamamlandikcaArtar_KaldigiYeriGosterir_SadeceSahibiGuncelleyebilir()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (owner, _) = await _factory.CreateUserAsync("Student");
        var (otherStudent, _) = await _factory.CreateUserAsync("Student");
        var (courseId, firstLesson) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var second = await instructor.PostAsJsonAsync($"/api/courses/{courseId}/lessons", new { title = "İkinci", durationMinutes = 5, orderNo = 2 });
        var secondLesson = (await second.Content.ReadFromJsonAsync<LessonDto>(TestJson.Options))!.Id;

        var enroll = await owner.PostAsJsonAsync("/api/enrollments", new { courseId });
        var enrollmentId = (await enroll.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!.Id;
        var url = $"/api/enrollments/{enrollmentId}/progress";

        var half = await owner.PatchAsJsonAsync(url, new { lessonId = firstLesson });
        var foreign = await otherStudent.PatchAsJsonAsync(url, new { lessonId = secondLesson });
        var unknown = await owner.PatchAsJsonAsync(url, new { lessonId = 999999 });
        var invalid = await owner.PatchAsJsonAsync(url, new { lessonId = 0 });
        var full = await owner.PatchAsJsonAsync(url, new { lessonId = secondLesson });
        var undone = await owner.PatchAsJsonAsync(url, new { lessonId = secondLesson, completed = false });

        var halfDto = (await half.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!;
        Assert.Equal(50, halfDto.ProgressPercent);
        Assert.Equal(secondLesson, halfDto.NextLessonId);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(100, (await full.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!.ProgressPercent);
        Assert.Equal(50, (await undone.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!.ProgressPercent);
    }

    [Fact]
    public async Task Kayit_OlmayanVeyaTaslakKursa404_EgitmenKayitOlamaz403()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (draftId, _) = await ApiFactory.CreateCourseWithLessonAsync(instructor, published: false);

        var missing = await student.PostAsJsonAsync("/api/enrollments", new { courseId = 999999 });
        var draft = await student.PostAsJsonAsync("/api/enrollments", new { courseId = draftId });
        var byInstructor = await instructor.PostAsJsonAsync("/api/enrollments", new { courseId = draftId });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, draft.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byInstructor.StatusCode);
    }

    [Fact]
    public async Task KursOgrencileri_SadeceKursunEgitmeniGorebilir()
    {
        var (owner, _) = await _factory.CreateUserAsync("Instructor");
        var (other, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (courseId, _) = await ApiFactory.CreateCourseWithLessonAsync(owner);
        (await student.PostAsJsonAsync("/api/enrollments", new { courseId })).EnsureSuccessStatusCode();

        var ownerView = await owner.GetFromJsonAsync<List<CourseStudentDto>>($"/api/courses/{courseId}/students", TestJson.Options);
        var otherView = await other.GetAsync($"/api/courses/{courseId}/students");

        Assert.Single(ownerView!);
        Assert.Equal(HttpStatusCode.Forbidden, otherView.StatusCode);
    }
}
