using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace OnlineKurs.Api.Filters;

/// <summary>
/// Aynı istek iki kez hızlıca gönderilirse (çift tıklama) veritabanındaki benzersizlik kuralı devreye girer;
/// bu durumda 500 yerine 409 döner.
/// </summary>
public class UniqueViolationHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } })
            return false;

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Bu işlem zaten yapılmış." },
            options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
