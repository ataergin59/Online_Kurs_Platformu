using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineKurs.Api.Filters;

/// <summary>
/// PostgreSQL metin alanlarında NUL (\0) karakterini kabul etmez. Böyle bir girdi veritabanına ulaşıp 500 hatasına
/// yol açmadan önce 400 doğrulama hatasıyla geri çevrilir.
/// </summary>
public class RejectNullCharacterFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        foreach (var (name, value) in context.ActionArguments)
        {
            if (value is null) continue;

            if (value is string text)
            {
                Check(name, text);
                continue;
            }

            foreach (var property in value.GetType().GetProperties().Where(p => p.PropertyType == typeof(string)))
                Check(property.Name, (string?)property.GetValue(value));
        }

        if (!context.ModelState.IsValid)
            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState));

        void Check(string field, string? text)
        {
            if (text?.Contains('\0') == true)
                context.ModelState.AddModelError(field, "Metin geçersiz karakter içeriyor.");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
