using System.Net;
using System.Net.Http.Json;

namespace OnlineKurs.Tests.Integration;

public class AuthEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthEndpointsTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Register_Basarili_201VeTokenDoner_AyniEpostaIkinciKez409Doner()
    {
        var client = _factory.CreateClient();
        var body = new { fullName = "Deniz Arslan", email = "deniz@test.com", password = "Sifre1234", role = "Student" };

        var first = await client.PostAsJsonAsync("/api/auth/register", body);
        var second = await client.PostAsJsonAsync("/api/auth/register", body with { email = "DENIZ@test.com" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Contains("\"token\"", await first.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Register_GecersizGirdi_400VeAlanHatalariDoner()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { fullName = "x", email = "eposta-degil", password = "123", role = "Admin" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("Email", json);
        Assert.Contains("Password", json);
        Assert.Contains("Role", json);
    }

    [Fact]
    public async Task Login_YanlisSifre_401Doner()
    {
        await _factory.CreateUserAsync("Student", "giris@test.com");
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "giris@test.com", password = "YanlisSifre1" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_TokenYoksa401_TokenVarsa200Doner()
    {
        var anonymous = _factory.CreateClient();
        var (client, auth) = await _factory.CreateUserAsync("Instructor");

        var withoutToken = await anonymous.GetAsync("/api/auth/me");
        var withToken = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
        Assert.Contains(auth.User.Email, await withToken.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Swagger_CanliDokumanErisilebilir_VeTumKaynaklariIcerir()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");
        var json = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"/api/courses\"", json);
        Assert.Contains("\"/api/enrollments\"", json);
        Assert.Contains("\"Bearer\"", json);
    }
}
