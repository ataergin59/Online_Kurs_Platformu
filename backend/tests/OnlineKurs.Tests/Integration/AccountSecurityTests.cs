using System.Net;
using System.Net.Http.Json;

namespace OnlineKurs.Tests.Integration;

public class AccountSecurityTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AccountSecurityTests(ApiFactory factory) => _factory = factory;

    private Task<HttpResponseMessage> Login(string email, string password) =>
        _factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, password });

    [Fact]
    public async Task SifreDegistirme_YanlisMevcut400_ZayifYeni400_DogruysaYeniSifreGecerliOlur()
    {
        var (client, auth) = await _factory.CreateUserAsync("Student");
        const string url = "/api/auth/change-password";

        var anonymous = await _factory.CreateClient().PostAsJsonAsync(url, new { currentPassword = "Sifre1234", newPassword = "Yeni12345" });
        var wrong = await client.PostAsJsonAsync(url, new { currentPassword = "yanlis", newPassword = "Yeni12345" });
        var weak = await client.PostAsJsonAsync(url, new { currentPassword = "Sifre1234", newPassword = "kisa" });
        var ok = await client.PostAsJsonAsync(url, new { currentPassword = "Sifre1234", newPassword = "Yeni12345" });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Contains("CurrentPassword", await wrong.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, ok.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Login(auth.User.Email, "Sifre1234")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login(auth.User.Email, "Yeni12345")).StatusCode);
    }

    [Fact]
    public async Task Giris_BesHataliDenemedenSonra429_DogruSifreyleDe_BaskaHesapEtkilenmez()
    {
        var (_, auth) = await _factory.CreateUserAsync("Student");
        var (_, other) = await _factory.CreateUserAsync("Student");

        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await Login(i % 2 == 0 ? auth.User.Email : auth.User.Email.ToUpperInvariant(), "yanlis")).StatusCode);
        var locked = await Login(auth.User.Email, "Sifre1234");

        Assert.Equal(HttpStatusCode.TooManyRequests, locked.StatusCode);
        Assert.True(locked.Headers.RetryAfter is not null);
        Assert.Equal(HttpStatusCode.OK, (await Login(other.User.Email, "Sifre1234")).StatusCode);
    }

    [Fact]
    public async Task Giris_BasariliGirisSayaciSifirlar_OlmayanHesapDaSinirlanir()
    {
        var (_, auth) = await _factory.CreateUserAsync("Student");
        for (var round = 0; round < 2; round++)
        {
            for (var i = 0; i < 4; i++) await Login(auth.User.Email, "yanlis");
            Assert.Equal(HttpStatusCode.OK, (await Login(auth.User.Email, "Sifre1234")).StatusCode);
        }

        for (var i = 0; i < 5; i++) await Login("yok@test.com", "yanlis");
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Login("yok@test.com", "yanlis")).StatusCode);
    }
}
