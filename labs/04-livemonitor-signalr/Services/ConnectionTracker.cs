using System.Collections.Concurrent;
using LiveMonitor.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace LiveMonitor.Services;

/// <summary>
/// Singleton-сервис: хранит активные подключения (connectionId -> комната)
/// и рассылает клиентам актуальное состояние через IHubContext.
/// </summary>
public class ConnectionTracker
{
    private readonly IHubContext<MonitorHub> _hub;
    private readonly ConcurrentDictionary<string, string> _connections = new();

    public ConnectionTracker(IHubContext<MonitorHub> hub)
    {
        _hub = hub;
    }

    // --- Задание 3: регистрация / удаление / обновление комнаты ---

    public async Task RegisterAsync(string connectionId)
    {
        _connections[connectionId] = string.Empty;
        await BroadcastStateAsync();
    }

    public async Task RemoveAsync(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
        await BroadcastStateAsync();
    }

    public async Task UpdateRoomAsync(string connectionId, string room)
    {
        if (_connections.ContainsKey(connectionId))
        {
            _connections[connectionId] = room;
            await BroadcastStateAsync();
        }
    }

    // Счётчик онлайн + (доп. средний уровень) полный список пользователей
    private async Task BroadcastStateAsync()
    {
        var users = _connections
            .Select(kv => new UserInfo(kv.Key, string.IsNullOrEmpty(kv.Value) ? "без комнаты" : kv.Value))
            .OrderBy(u => u.ConnectionId)
            .ToList();

        await _hub.Clients.All.SendAsync("OnlineCount", users.Count);
        await _hub.Clients.All.SendAsync("UsersUpdated", users);
    }

    // --- Системное сообщение всем ---
    public Task SendSystemMessageAsync(string text) =>
        _hub.Clients.All.SendAsync("SystemMessage", text);

    // --- Задание 5: адресная отправка через контекст хаба ---
    public Task SendToRoomAsync(string room, string text) =>
        _hub.Clients.Group(room).SendAsync("RoomNotification", room, text);

    public Task SendPrivateAsync(string connectionId, string text) =>
        _hub.Clients.Client(connectionId).SendAsync("PrivateMessage", "Сервер (HTTP)", text);
}

public record UserInfo(string ConnectionId, string Room);
