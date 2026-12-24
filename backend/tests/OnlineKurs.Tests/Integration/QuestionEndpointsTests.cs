using System.Net;
using System.Net.Http.Json;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Integration;

public class QuestionEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public QuestionEndpointsTests(ApiFactory factory) => _factory = factory;

    private static async Task<T> Read<T>(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(TestJson.Options))!;
    }

    [Fact]
    public async Task Soru_KayitliOgrenciSorar_EgitmenYanitlar_KayitsizGoremez()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (otherInstructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (outsider, _) = await _factory.CreateUserAsync("Student");
        var (courseId, lessonId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var url = $"/api/courses/{courseId}/lessons/{lessonId}/questions";

        var notEnrolled = await student.PostAsJsonAsync(url, new { text = "Kayıtsız soru?" });
        (await student.PostAsJsonAsync("/api/enrollments", new { courseId })).EnsureSuccessStatusCode();
        var blank = await student.PostAsJsonAsync(url, new { text = "        " });
        var created = await student.PostAsJsonAsync(url, new { text = "  Bu komut neden çalışmıyor?  " });
        var question = await Read<LessonQuestionDto>(created);
        var studentAnswer = await student.PutAsJsonAsync($"{url}/{question.Id}/answer", new { text = "Kendi yanıtım" });
        var foreignAnswer = await otherInstructor.PutAsJsonAsync($"{url}/{question.Id}/answer", new { text = "Yabancı yanıt" });
        var answered = await Read<LessonQuestionDto>(await instructor.PutAsJsonAsync($"{url}/{question.Id}/answer", new { text = "Noktalı virgül eksik." }));
        var list = await Read<List<LessonQuestionDto>>(await student.GetAsync(url));

        Assert.Equal(HttpStatusCode.Forbidden, notEnrolled.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, blank.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Bu komut neden çalışmıyor?", question.Text);
        Assert.Null(question.Answer);
        Assert.Equal(HttpStatusCode.Forbidden, studentAnswer.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignAnswer.StatusCode);
        Assert.Equal("Noktalı virgül eksik.", answered.Answer);
        Assert.NotNull(answered.AnsweredAt);
        Assert.Equal("Noktalı virgül eksik.", Assert.Single(list).Answer);
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _factory.CreateClient().GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Soru_BaskaKursunDersi404_BaskasininSorusuSilinemez_SahibiVeEgitmenSiler()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (asker, _) = await _factory.CreateUserAsync("Student");
        var (classmate, _) = await _factory.CreateUserAsync("Student");
        var (courseId, lessonId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var (_, otherLessonId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        foreach (var s in new[] { asker, classmate })
            (await s.PostAsJsonAsync("/api/enrollments", new { courseId })).EnsureSuccessStatusCode();
        var url = $"/api/courses/{courseId}/lessons/{lessonId}/questions";

        var mismatch = await asker.PostAsJsonAsync($"/api/courses/{courseId}/lessons/{otherLessonId}/questions", new { text = "Yanlış ders?" });
        var first = await Read<LessonQuestionDto>(await asker.PostAsJsonAsync(url, new { text = "Birinci soru?" }));
        var second = await Read<LessonQuestionDto>(await asker.PostAsJsonAsync(url, new { text = "İkinci soru?" }));

        Assert.Equal(HttpStatusCode.NotFound, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await classmate.DeleteAsync($"{url}/{first.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await asker.DeleteAsync($"{url}/{first.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await instructor.DeleteAsync($"{url}/{second.Id}")).StatusCode);
    }

    [Fact]
    public async Task EgitmenOzeti_OgrenciGelirVeBekleyenSorular_YalnizcaKendiKurslari()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (other, _) = await _factory.CreateUserAsync("Instructor");
        var (student, auth) = await _factory.CreateUserAsync("Student");
        var (paidId, paidLesson) = await ApiFactory.CreateCourseWithLessonAsync(instructor, price: 150);
        var (freeId, freeLesson) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        const string url = "/api/instructors/me/summary";

        (await student.PostAsJsonAsync("/api/cart", new { courseId = paidId })).EnsureSuccessStatusCode();
        (await student.PostAsync("/api/cart/checkout", null)).EnsureSuccessStatusCode();
        var enrollment = await Read<MyEnrollmentDto>(await student.PostAsJsonAsync("/api/enrollments", new { courseId = freeId }));
        (await student.PatchAsJsonAsync($"/api/enrollments/{enrollment.Id}/progress", new { lessonId = freeLesson })).EnsureSuccessStatusCode();
        var asked = await Read<LessonQuestionDto>(await student.PostAsJsonAsync($"/api/courses/{paidId}/lessons/{paidLesson}/questions", new { text = "Bekleyen soru?" }));

        var summary = await Read<InstructorSummaryDto>(await instructor.GetAsync(url));
        var empty = await Read<InstructorSummaryDto>(await other.GetAsync(url));
        (await instructor.PutAsJsonAsync($"/api/courses/{paidId}/lessons/{paidLesson}/questions/{asked.Id}/answer", new { text = "Yanıt burada." })).EnsureSuccessStatusCode();
        var after = await Read<InstructorSummaryDto>(await instructor.GetAsync(url));

        Assert.Equal(1, summary.StudentCount); // aynı öğrenci iki kursta: bir kişi
        Assert.Equal(2, summary.EnrollmentCount);
        Assert.Equal(50, summary.CompletionPercent);
        Assert.Equal(150, summary.Revenue);
        var pending = Assert.Single(summary.PendingQuestions);
        Assert.Equal((paidId, paidLesson, auth.User.FullName), (pending.CourseId, pending.LessonId, pending.StudentName));
        Assert.Equal((0, 0, 0m), (empty.StudentCount, empty.CompletionPercent, empty.Revenue));
        Assert.Empty(empty.PendingQuestions);
        Assert.Empty(after.PendingQuestions);
        Assert.Equal(HttpStatusCode.Forbidden, (await student.GetAsync(url)).StatusCode);
    }
}
