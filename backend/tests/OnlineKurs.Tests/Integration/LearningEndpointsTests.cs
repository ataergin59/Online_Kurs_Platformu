using System.Net;
using System.Net.Http.Json;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Integration;

public class LearningEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public LearningEndpointsTests(ApiFactory factory) => _factory = factory;

    private static object Question(string text, int correct) => new
    {
        text, options = new[] { "Birinci", "İkinci", "Üçüncü", "Dördüncü" }, correctIndex = correct
    };

    private static async Task<T> Read<T>(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<T>(TestJson.Options))!;

    [Fact]
    public async Task Sinav_BolumlerBitmeden403_KalincaSertifikaYok_GecinceSertifikaDogrulanabilir()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (courseId, lessonId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var q1 = await Read<QuizQuestionManageDto>(await instructor.PostAsJsonAsync($"/api/courses/{courseId}/quiz/questions", Question("Birinci soru?", 0)));
        var q2 = await Read<QuizQuestionManageDto>(await instructor.PostAsJsonAsync($"/api/courses/{courseId}/quiz/questions", Question("İkinci soru?", 3)));
        var enrollment = await Read<MyEnrollmentDto>(await student.PostAsJsonAsync("/api/enrollments", new { courseId }));
        var attemptUrl = $"/api/courses/{courseId}/quiz/attempts";
        var allCorrect = new { answers = new[] { new { questionId = q1.Id, optionIndex = 0 }, new { questionId = q2.Id, optionIndex = 3 } } };

        var early = await student.GetAsync($"/api/courses/{courseId}/quiz");
        var earlyAttempt = await student.PostAsJsonAsync(attemptUrl, allCorrect);
        (await student.PatchAsJsonAsync($"/api/enrollments/{enrollment.Id}/progress", new { lessonId })).EnsureSuccessStatusCode();
        var quizJson = await student.GetStringAsync($"/api/courses/{courseId}/quiz");
        var failed = await Read<QuizResultDto>(await student.PostAsJsonAsync(attemptUrl, new { answers = new object?[] { null, new { questionId = q1.Id, optionIndex = 0 } } }));
        var passed = await Read<QuizResultDto>(await student.PostAsJsonAsync(attemptUrl, allCorrect));
        var publicView = await _factory.CreateClient().GetFromJsonAsync<CertificateDto>($"/api/certificates/{passed.CertificateCode}", TestJson.Options);
        var fake = await _factory.CreateClient().GetAsync("/api/certificates/OK-SAHTE");

        Assert.Equal(HttpStatusCode.Forbidden, early.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, earlyAttempt.StatusCode);
        Assert.DoesNotContain("correctIndex", quizJson);
        Assert.False(failed.Passed);
        Assert.Equal(50, failed.Score);
        Assert.Null(failed.CertificateCode);
        Assert.Equal(new[] { q2.Id }, failed.WrongQuestionIds);
        Assert.True(passed.Passed);
        Assert.Equal(courseId, publicView!.CourseId);
        Assert.Equal(HttpStatusCode.NotFound, fake.StatusCode);
    }

    [Fact]
    public async Task SinavSorulari_SadeceKursunEgitmeniYonetebilir_EksikSecenek400()
    {
        var (owner, _) = await _factory.CreateUserAsync("Instructor");
        var (other, _) = await _factory.CreateUserAsync("Instructor");
        var (courseId, _) = await ApiFactory.CreateCourseWithLessonAsync(owner);
        var url = $"/api/courses/{courseId}/quiz/questions";

        var foreign = await other.PostAsJsonAsync(url, Question("Yetkisiz soru?", 0));
        var foreignRead = await other.GetAsync(url);
        var invalid = await owner.PostAsJsonAsync(url, new { text = "Eksik soru?", options = new[] { "Tek" }, correctIndex = 0 });
        var ok = await owner.PostAsJsonAsync(url, Question("Geçerli soru?", 1));

        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignRead.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
    }

    [Fact]
    public async Task Sepet_UcretliKursDogrudanKayit400_SatinAlincaKayitOlusur_SepetBosalir()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (paidId, _) = await ApiFactory.CreateCourseWithLessonAsync(instructor, price: 150);
        var (freeId, _) = await ApiFactory.CreateCourseWithLessonAsync(instructor);

        var direct = await student.PostAsJsonAsync("/api/enrollments", new { courseId = paidId });
        var emptyCheckout = await student.PostAsync("/api/cart/checkout", null);
        var added = await student.PostAsJsonAsync("/api/cart", new { courseId = paidId });
        var again = await student.PostAsJsonAsync("/api/cart", new { courseId = paidId });
        var free = await student.PostAsJsonAsync("/api/cart", new { courseId = freeId });
        var order = await student.PostAsync("/api/cart/checkout", null);
        var cart = await student.GetFromJsonAsync<CartDto>("/api/cart", TestJson.Options);
        var mine = await student.GetFromJsonAsync<List<MyEnrollmentDto>>("/api/enrollments/me", TestJson.Options);

        Assert.Equal(HttpStatusCode.BadRequest, direct.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, emptyCheckout.StatusCode);
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, free.StatusCode);
        Assert.Equal(150, (await Read<OrderDto>(order)).Total);
        Assert.Empty(cart!.Items);
        Assert.Equal(paidId, Assert.Single(mine!).CourseId);

        // Kaydını silen öğrenci satın aldığı kursa yeniden ücret ödemeden kayıt olabilir.
        (await student.DeleteAsync($"/api/enrollments/{mine![0].Id}")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, (await student.PostAsJsonAsync("/api/enrollments", new { courseId = paidId })).StatusCode);
    }

    [Fact]
    public async Task Degerlendirme_KayitliOlmayan403_KayitliOgrenciPuanlar_OrtalamaListedeGorunur()
    {
        var (instructor, auth) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (courseId, _) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var url = $"/api/courses/{courseId}/reviews/me";

        var before = await student.PutAsJsonAsync(url, new { rating = 5, comment = "x" });
        (await student.PostAsJsonAsync("/api/enrollments", new { courseId })).EnsureSuccessStatusCode();
        var invalid = await student.PutAsJsonAsync(url, new { rating = 6 });
        (await student.PutAsJsonAsync(url, new { rating = 2, comment = "ilk" })).EnsureSuccessStatusCode();
        (await student.PutAsJsonAsync(url, new { rating = 4, comment = "güncel" })).EnsureSuccessStatusCode();
        var list = await student.GetFromJsonAsync<PagedResult<CourseListItemDto>>($"/api/courses?instructorId={auth.User.InstructorId}", TestJson.Options);

        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var course = Assert.Single(list!.Items);
        Assert.Equal(4, course.AverageRating);
        Assert.Equal(1, course.ReviewCount);
    }

    [Fact]
    public async Task OnizlemeDersi_GirisYapmadanAcilir_DigerDers401_FavoriEklenipCikarilir()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");
        var (student, _) = await _factory.CreateUserAsync("Student");
        var (courseId, lockedId) = await ApiFactory.CreateCourseWithLessonAsync(instructor);
        var preview = await Read<LessonDto>(await instructor.PostAsJsonAsync($"/api/courses/{courseId}/lessons",
            new { title = "Tanıtım", content = "Herkese açık", durationMinutes = 3, orderNo = 2, isFreePreview = true }));
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await anonymous.GetAsync($"/api/courses/{courseId}/lessons/{preview.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync($"/api/courses/{courseId}/lessons/{lockedId}")).StatusCode);

        (await student.PutAsync($"/api/favorites/{courseId}", null)).EnsureSuccessStatusCode();
        (await student.PutAsync($"/api/favorites/{courseId}", null)).EnsureSuccessStatusCode();
        Assert.Single((await student.GetFromJsonAsync<List<CourseListItemDto>>("/api/favorites", TestJson.Options))!);
        (await student.DeleteAsync($"/api/favorites/{courseId}")).EnsureSuccessStatusCode();
        Assert.Empty((await student.GetFromJsonAsync<List<CourseListItemDto>>("/api/favorites", TestJson.Options))!);
    }
}
