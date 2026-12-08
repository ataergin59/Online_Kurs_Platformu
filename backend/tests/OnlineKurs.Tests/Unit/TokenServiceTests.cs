using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using OnlineKurs.Api.Entities;
using OnlineKurs.Api.Options;
using OnlineKurs.Api.Services;

namespace OnlineKurs.Tests.Unit;

public class TokenServiceTests
{
    private static JwtTokenService CreateService() => new(Options.Create(new JwtOptions
    {
        Issuer = "test-issuer",
        Audience = "test-audience",
        Key = "test-icin-en-az-otuz-iki-karakterlik-anahtar",
        ExpiresMinutes = 60
    }));

    [Fact]
    public void CreateToken_KullaniciIdVeRolClaimleriniIcerir()
    {
        var user = new User { Id = 42, FullName = "Test Eğitmen", Email = "egitmen@test.com", Role = Roles.Instructor };

        var (token, _) = CreateService().CreateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("test-issuer", jwt.Issuer);
        Assert.Contains("test-audience", jwt.Audiences);
        Assert.Equal("42", jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal(Roles.Instructor, jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void CreateToken_SureyiYapilandirmadanAlir()
    {
        var before = DateTime.UtcNow;

        var (_, expiresAt) = CreateService().CreateToken(new User { Id = 1, Email = "a@b.com", Role = Roles.Student });

        Assert.InRange(expiresAt, before.AddMinutes(59), before.AddMinutes(61));
    }
}
