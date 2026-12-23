using System.Net;
using System.Net.Http.Json;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Integration;

public class CourseEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public CourseEndpointsTests(ApiFactory factory) => _factory = factory;

    private static object NewCourse(string title = "Yeni Kurs", bool published = true) => new
    {
        title, description = "Açıklama", category = "Yazılım", level = "Beginner", price = 100, isPublished = published
    };

    [Fact]
    public async Task KursOlusturma_GirisYoksa401_Ogrenciyse403Doner()
    {
        var anonymous = _factory.CreateClient();
        var (student, _) = await _factory.CreateUserAsync("Student");

        var a = await anonymous.PostAsJsonAsync("/api/courses", NewCourse());
        var s = await student.PostAsJsonAsync("/api/courses", NewCourse());

        Assert.Equal(HttpStatusCode.Unauthorized, a.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, s.StatusCode);
    }

    [Fact]
    public async Task KursYasamDongusu_Olustur201_BaskaEgitmen403_Guncelle200_Sil204_Sonra404()
    {
        var (owner, _) = await _factory.CreateUserAsync("Instructor");
        var (other, _) = await _factory.CreateUserAsync("Instructor");

        var created = await owner.PostAsJsonAsync("/api/courses", NewCourse("Docker Temelleri"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        var id = (await created.Content.ReadFromJsonAsync<CourseDetailDto>(TestJson.Options))!.Id;

        var foreignUpdate = await other.PutAsJsonAsync($"/api/courses/{id}", NewCourse("Ele geçirildi"));
        var ownerUpdate = await owner.PutAsJsonAsync($"/api/courses/{id}", NewCourse("Docker ve Compose"));
        var foreignDelete = await other.DeleteAsync($"/api/courses/{id}");
        var ownerDelete = await owner.DeleteAsync($"/api/courses/{id}");
        var afterDelete = await owner.GetAsync($"/api/courses/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerUpdate.StatusCode);
        Assert.Equal("Docker ve Compose", (await ownerUpdate.Content.ReadFromJsonAsync<CourseDetailDto>(TestJson.Options))!.Title);
        Assert.Equal(HttpStatusCode.Forbidden, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ownerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task KursOlusturma_GecersizGirdi_400Doner()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");

        var response = await instructor.PostAsJsonAsync("/api/courses",
            new { title = "x", category = "", level = "Beginner", price = -5, isPublished = true });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Title", json);
        Assert.Contains("Price", json);
    }

    [Fact]
    public async Task TaslakKurs_ZiyaretciyeGorunmez_SahibineGorunur()
    {
        var (owner, _) = await _factory.CreateUserAsync("Instructor");
        var (courseId, _) = await ApiFactory.CreateCourseWithLessonAsync(owner, published: false);
        var anonymous = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/api/courses/{courseId}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync($"/api/courses/{courseId}")).StatusCode);
    }

    [Fact]
    public async Task KursListesi_SayfalamaVeKategoriFiltresiUygulanir()
    {
        var (instructor, auth) = await _factory.CreateUserAsync("Instructor");
        for (var i = 1; i <= 5; i++)
        {
            var body = new { title = $"Sayfa Kursu {i}", description = "", category = "Sayfalama", level = "Beginner", price = i * 10, isPublished = true };
            (await instructor.PostAsJsonAsync("/api/courses", body)).EnsureSuccessStatusCode();
        }
        var client = _factory.CreateClient();

        var page2 = await client.GetFromJsonAsync<PagedResult<CourseListItemDto>>(
            $"/api/courses?category=sayfalama&instructorId={auth.User.InstructorId}&pageSize=2&page=2&sort=price_asc", TestJson.Options);
        var invalid = await client.GetAsync("/api/courses?pageSize=500");

        Assert.NotNull(page2);
        Assert.Equal(5, page2.TotalCount);
        Assert.Equal(3, page2.TotalPages);
        Assert.Equal(new[] { 30m, 40m }, page2.Items.Select(c => c.Price));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task KursListesi_CokBuyukSayfaNumarasi_400Doner()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/courses?page={int.MaxValue}&pageSize=50");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NulKarakteriIcerenMetin_400Doner()
    {
        var (instructor, _) = await _factory.CreateUserAsync("Instructor");

        var query = await instructor.GetAsync("/api/courses?search=%00a");
        var body = await instructor.PostAsJsonAsync("/api/courses", NewCourse("Gecersiz\0Baslik"));

        Assert.Equal(HttpStatusCode.BadRequest, query.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, body.StatusCode);
    }
}
