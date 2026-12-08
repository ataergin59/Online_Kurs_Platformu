using OnlineKurs.Api.Services;

namespace OnlineKurs.Tests.Unit;

public class PasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_DuzMetinSaklamaz_VeBcryptFormatindadir()
    {
        var hash = _hasher.Hash("Sifre1234");

        Assert.NotEqual("Sifre1234", hash);
        Assert.StartsWith("$2", hash);
    }

    [Fact]
    public void Hash_AyniSifreIcinFarkliSaltUretir()
    {
        Assert.NotEqual(_hasher.Hash("Sifre1234"), _hasher.Hash("Sifre1234"));
    }

    [Theory]
    [InlineData("Sifre1234", true)]
    [InlineData("sifre1234", false)]
    [InlineData("YanlisSifre9", false)]
    public void Verify_SadeceDogruSifredeTrueDoner(string denenen, bool beklenen)
    {
        var hash = _hasher.Hash("Sifre1234");

        Assert.Equal(beklenen, _hasher.Verify(denenen, hash));
    }

    [Fact]
    public void Verify_GecersizHashIcinHataFirlatmazFalseDoner()
    {
        Assert.False(_hasher.Verify("Sifre1234", "bu-bir-hash-degil"));
    }
}
