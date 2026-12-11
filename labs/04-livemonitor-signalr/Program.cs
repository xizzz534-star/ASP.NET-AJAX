using LiveMonitor.Hubs;
using LiveMonitor.Services;

var builder = WebApplication.CreateBuilder(args);

// Подготовка: SignalR + сервис состояния (singleton) + CORS
builder.Services.AddSignalR();
builder.Services.AddSingleton<ConnectionTracker>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .SetIsOriginAllowed(_ => true)   // для учебного проекта разрешаем любой origin
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());            // нужно для SignalR (WebSockets/cookies)
});

var app = builder.Build();

app.UseCors("Frontend");
app.UseDefaultFiles();   // index.html по умолчанию
app.UseStaticFiles();    // wwwroot

app.MapHub<MonitorHub>("/monitorHub");

// Задание 3: HTTP POST -> системное сообщение всем клиентам
app.MapPost("/api/system", async (SystemMessageDto dto, ConnectionTracker tracker) =>
{
    var text = string.IsNullOrWhiteSpace(dto.Text) ? "Системное сообщение от сервера" : dto.Text;
    await tracker.SendSystemMessageAsync(text);
    return Results.Ok(new { sent = true });
});

// Задание 5: HTTP POST -> уведомление в комнату
app.MapPost("/api/room-notify", async (RoomNotifyDto dto, ConnectionTracker tracker) =>
{
    if (string.IsNullOrWhiteSpace(dto.Room) || string.IsNullOrWhiteSpace(dto.Text))
        return Results.BadRequest(new { error = "Нужны room и text" });

    await tracker.SendToRoomAsync(dto.Room, dto.Text);
    return Results.Ok(new { sent = true });
});

// Задание 5: HTTP POST -> приватное сообщение клиенту
app.MapPost("/api/private", async (PrivateDto dto, ConnectionTracker tracker) =>
{
    if (string.IsNullOrWhiteSpace(dto.ConnectionId) || string.IsNullOrWhiteSpace(dto.Text))
        return Results.BadRequest(new { error = "Нужны connectionId и text" });

    await tracker.SendPrivateAsync(dto.ConnectionId, dto.Text);
    return Results.Ok(new { sent = true });
});

app.Run();

public record SystemMessageDto(string? Text);
public record RoomNotifyDto(string Room, string Text);
public record PrivateDto(string ConnectionId, string Text);
