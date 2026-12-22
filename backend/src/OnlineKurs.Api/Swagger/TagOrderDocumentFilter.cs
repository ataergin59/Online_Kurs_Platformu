using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlineKurs.Api.Swagger;

/// <summary>Swagger arayüzünde etiketlerin ("1. Kimlik Doğrulama", "2. Kurslar"...) numara sırasıyla görünmesini sağlar.</summary>
public class TagOrderDocumentFilter : IDocumentFilter
{
    private static readonly Dictionary<string, string> Descriptions = new()
    {
        ["1. Kimlik Doğrulama"] = "Kayıt, giriş (JWT) ve oturumdaki kullanıcı",
        ["2. Kurslar"] = "Kurs listeleme (arama, filtre, sıralama, sayfalama) ve kurs yönetimi",
        ["3. Bölümler (Dersler)"] = "Bir kursa ait bölümler; içerik yalnızca kayıtlı öğrenci, eğitmen ve admin için",
        ["4. Kayıtlar"] = "Öğrencilerin kurslara kaydı, ilerleme takibi ve kurs öğrenci listesi",
        ["5. Eğitmenler"] = "Eğitmen profilleri"
    };

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var used = swaggerDoc.Paths.Values
            .SelectMany(p => p.Operations.Values)
            .SelectMany(o => o.Tags)
            .GroupBy(t => t.Name)
            .Select(g => g.First());

        var described = (swaggerDoc.Tags ?? new List<OpenApiTag>()).ToDictionary(t => t.Name);
        foreach (var (name, description) in Descriptions)
            described[name] = new OpenApiTag { Name = name, Description = description };
        swaggerDoc.Tags = used
            .Select(t => described.TryGetValue(t.Name, out var d) ? d : new OpenApiTag { Name = t.Name })
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();
    }
}
