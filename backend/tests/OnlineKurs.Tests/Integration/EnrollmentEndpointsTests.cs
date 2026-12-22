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
    public async Task Ilerleme_SadeceKaydinSahibiGuncelleyebilir_GecersizDeger400()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (owner, _) = await _factory.CreateUserAsync("Student");
        var (otherStudent, _) = await _factory.CreateUserAsync("Student");
        var (courseId, _) = await ApiFactory.CreateCourseWithLessonAsync(instructor);

        var enroll = await owner.PostAsJsonAsync("/api/enrollments", new { courseId });
        var enrollmentId = (await enroll.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!.Id;
        var url = $"/api/enrollments/{enrollmentId}/progress";

        var ok = await owner.PatchAsJsonAsync(url, new { progressPercent = 60 });
        var foreign = await otherStudent.PatchAsJsonAsync(url, new { progressPercent = 100 });
        var invalid = await owner.PatchAsJsonAsync(url, new { progressPercent = 150 });

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(60, (await ok.Content.ReadFromJsonAsync<MyEnrollmentDto>(TestJson.Options))!.ProgressPercent);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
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
