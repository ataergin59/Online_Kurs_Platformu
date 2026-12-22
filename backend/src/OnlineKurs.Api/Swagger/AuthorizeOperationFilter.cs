using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlineKurs.Api.Swagger;

/// <summary>
/// Yalnızca [Authorize] ile korunan uç noktalara Bearer gereksinimi (kilit simgesi) ekler
/// ve gerekli rolleri açıklamaya yazar. [AllowAnonymous] olanlar herkese açık kalır.
/// </summary>
public class AuthorizeOperationFilter : IOperationFilter
{
    private static readonly OpenApiSecurityScheme BearerScheme = new()
    {
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var attributes = context.MethodInfo.GetCustomAttributes(true)
            .Concat(context.MethodInfo.DeclaringType?.GetCustomAttributes(true) ?? Array.Empty<object>())
            .ToList();

        if (attributes.OfType<IAllowAnonymous>().Any()) return;
        var authorize = attributes.OfType<AuthorizeAttribute>().ToList();
        if (authorize.Count == 0) return;

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new() { [BearerScheme] = Array.Empty<string>() }
        };

        // Metoda en yakın rol tanımı geçerlidir (metot > controller).
        var methodRoles = context.MethodInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>()
            .Select(a => a.Roles).FirstOrDefault(r => !string.IsNullOrEmpty(r));
        var roles = methodRoles ?? authorize.Select(a => a.Roles).FirstOrDefault(r => !string.IsNullOrEmpty(r));
        var note = string.IsNullOrEmpty(roles)
            ? "🔒 Giriş yapmış herhangi bir kullanıcı."
            : $"🔒 Gerekli rol: **{roles.Replace(",", " / ")}**";
        operation.Description = string.IsNullOrEmpty(operation.Description) ? note : $"{note}\n\n{operation.Description}";
    }
}
