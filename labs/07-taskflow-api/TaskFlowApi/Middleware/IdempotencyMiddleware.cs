using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Data;
using TaskFlowApi.Entities;

namespace TaskFlowApi.Middleware;

/// <summary>Идемпотентность для POST /api/v2/tasks через заголовок X-Idempotency-Key.</summary>
public partial class IdempotencyMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Idempotency-Key";

    [GeneratedRegex(@"^/api/v2/tasks/?$", RegexOptions.IgnoreCase)]
    private static partial Regex TargetPath();

    public async Task InvokeAsync(HttpContext ctx, AppDbContext db)
    {
        if (!HttpMethods.IsPost(ctx.Request.Method) || !TargetPath().IsMatch(ctx.Request.Path.Value ?? ""))
        {
            await next(ctx);
            return;
        }

        if (!ctx.Request.Headers.TryGetValue(HeaderName, out var raw) || !Guid.TryParse(raw.ToString(), out var guid))
        {
            await Results.Problem(statusCode: 400, title: "Bad Request",
                detail: $"Заголовок {HeaderName} обязателен и должен быть GUID").ExecuteAsync(ctx);
            return;
        }

        var key = guid.ToString();

        ctx.Request.EnableBuffering();
        string body;
        using (var reader = new StreamReader(ctx.Request.Body, Encoding.UTF8, leaveOpen: true))
            body = await reader.ReadToEndAsync();
        ctx.Request.Body.Position = 0;
        var hash = Hash(body);

        var existing = await db.IdempotencyRecords.AsNoTracking().FirstOrDefaultAsync(r => r.Key == key);
        if (existing is not null)
        {
            if (existing.RequestBodyHash != hash)
            {
                await Results.Problem(statusCode: 409, title: "Conflict",
                    detail: "Idempotency key reused with different body").ExecuteAsync(ctx);
                return;
            }

            ctx.Response.StatusCode = existing.StatusCode;
            ctx.Response.ContentType = "application/json; charset=utf-8";
            if (!string.IsNullOrEmpty(existing.Location)) ctx.Response.Headers.Location = existing.Location;
            ctx.Response.Headers["Idempotency-Replayed"] = "true";
            await ctx.Response.WriteAsync(existing.ResponseBody);
            return;
        }

        // Первый запрос с этим ключом: выполняем и перехватываем ответ
        var originalBody = ctx.Response.Body;
        using var buffer = new MemoryStream();
        ctx.Response.Body = buffer;
        try
        {
            await next(ctx);
        }
        finally
        {
            ctx.Response.Body = originalBody;
        }

        var responseText = Encoding.UTF8.GetString(buffer.ToArray());
        if (ctx.Response.StatusCode is >= 200 and < 300)
        {
            db.IdempotencyRecords.Add(new IdempotencyRecord
            {
                Key = key, RequestBodyHash = hash, ResponseBody = responseText,
                StatusCode = ctx.Response.StatusCode,
                Location = ctx.Response.Headers.Location.ToString(),
                CreatedAt = DateTime.UtcNow
            });
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateException) { /* гонка двух одинаковых запросов — игнорируем */ }
        }

        buffer.Position = 0;
        await buffer.CopyToAsync(originalBody);
    }

    private static string Hash(string body)
    {
        string canonical;
        try { canonical = JsonSerializer.Serialize(JsonDocument.Parse(body).RootElement); }
        catch (JsonException) { canonical = body; }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }
}
