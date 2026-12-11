using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlowApi.Exceptions;

/// <summary>Единый обработчик исключений. Не раскрывает stack trace и детали внутренних ошибок.</summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int status;
        string title, detail;

        switch (exception)
        {
            case NotFoundException nf:
                status = StatusCodes.Status404NotFound; title = "Not found"; detail = nf.Message;
                logger.LogWarning("Not found: {Message}", nf.Message);
                break;
            case BusinessRuleException br:
                status = StatusCodes.Status422UnprocessableEntity; title = "Business rule violation"; detail = br.Message;
                logger.LogWarning("Business rule violation: {Message}", br.Message);
                break;
            default:
                status = StatusCodes.Status500InternalServerError; title = "Internal Server Error";
                detail = "Внутренняя ошибка сервера";
                logger.LogError(exception, "Необработанное исключение");
                break;
        }

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = title, Detail = detail, Instance = context.Request.Path },
            options: null, contentType: "application/problem+json", cancellationToken: ct);
        return true;
    }
}
