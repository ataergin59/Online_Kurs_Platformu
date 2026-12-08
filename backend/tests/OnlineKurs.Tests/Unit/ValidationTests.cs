using System.ComponentModel.DataAnnotations;
using OnlineKurs.Api.Dtos;

namespace OnlineKurs.Tests.Unit;

/// <summary>Sunucu tarafı girdi doğrulama kuralları.</summary>
public class ValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static RegisterRequest ValidRegister() => new()
    {
        FullName = "Ali Öztürk",
        Email = "ali@test.com",
        Password = "Sifre1234",
        Role = "Student"
    };

    [Fact]
    public void Register_GecerliIstekHataVermez()
    {
        Assert.Empty(Validate(ValidRegister()));
    }

    [Fact]
    public void Register_AdminRoluIleKayitReddedilir()
    {
        var request = ValidRegister();
        request.Role = "Admin";

        Assert.Contains(Validate(request), r => r.MemberNames.Contains(nameof(RegisterRequest.Role)));
    }

    [Theory]
    [InlineData("kisa1")]        // 8 karakterden kısa
    [InlineData("sadeceharf")]   // rakam yok
    [InlineData("12345678")]     // harf yok
    public void Register_ZayifSifreReddedilir(string password)
    {
        var request = ValidRegister();
        request.Password = password;

        Assert.Contains(Validate(request), r => r.MemberNames.Contains(nameof(RegisterRequest.Password)));
    }

    [Fact]
    public void CourseQuery_MinFiyatMaxFiyattanBuyukOlamaz()
    {
        var query = new CourseQuery { MinPrice = 300, MaxPrice = 100 };

        Assert.Contains(Validate(query), r => r.MemberNames.Contains(nameof(CourseQuery.MinPrice)));
    }

    [Theory]
    [InlineData(0, 10, "newest")]
    [InlineData(1, 500, "newest")]
    [InlineData(1, 10, "drop table")]
    public void CourseQuery_GecersizSayfalamaVeSiralamaReddedilir(int page, int pageSize, string sort)
    {
        var query = new CourseQuery { Page = page, PageSize = pageSize, Sort = sort };

        Assert.NotEmpty(Validate(query));
    }

    [Fact]
    public void LessonRequest_JavascriptVideoAdresiReddedilir()
    {
        var request = new LessonUpsertRequest
        {
            Title = "Giriş",
            DurationMinutes = 10,
            OrderNo = 1,
            VideoUrl = "javascript:alert(1)"
        };

        Assert.Contains(Validate(request), r => r.MemberNames.Contains(nameof(LessonUpsertRequest.VideoUrl)));
    }

    [Theory]
    [InlineData(25, 10, 3)]
    [InlineData(20, 10, 2)]
    [InlineData(0, 10, 0)]
    public void PagedResult_ToplamSayfaSayisiniDogruHesaplar(int total, int pageSize, int expectedPages)
    {
        var result = new PagedResult<int>(Array.Empty<int>(), 1, pageSize, total);

        Assert.Equal(expectedPages, result.TotalPages);
    }
}
