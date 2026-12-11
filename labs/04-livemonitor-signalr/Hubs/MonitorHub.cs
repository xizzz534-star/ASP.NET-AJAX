using System.Runtime.CompilerServices;
using LiveMonitor.Services;
using Microsoft.AspNetCore.SignalR;

namespace LiveMonitor.Hubs;

public class MonitorHub : Hub
{
    private readonly ConnectionTracker _tracker;

    public MonitorHub(ConnectionTracker tracker)
    {
        _tracker = tracker;
    }

    // ===== Задание 1: подключение / отключение / широковещание =====

    public override async Task OnConnectedAsync()
    {
        await _tracker.RegisterAsync(Context.ConnectionId);
        await Clients.Others.SendAsync("UserConnected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await _tracker.RemoveAsync(Context.ConnectionId);
        await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(string text)
    {
        await Clients.All.SendAsync("ReceiveMessage", Context.ConnectionId, text);
    }

    // ===== Задание 2: группы (комнаты) =====

    public async Task JoinRoom(string room)
    {
        if (string.IsNullOrWhiteSpace(room)) return;

        await Groups.AddToGroupAsync(Context.ConnectionId, room);
        await _tracker.UpdateRoomAsync(Context.ConnectionId, room);   // Задание 3
        await Clients.Caller.SendAsync("JoinedRoom", room);
    }

    public async Task LeaveRoom(string room)
    {
        if (string.IsNullOrWhiteSpace(room)) return;

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, room);
        await _tracker.UpdateRoomAsync(Context.ConnectionId, string.Empty);
        await Clients.Caller.SendAsync("LeftRoom", room);
    }

    public async Task SendToRoom(string room, string text)
    {
        if (string.IsNullOrWhiteSpace(room)) return;

        await Clients.Group(room).SendAsync("RoomMessage", room, Context.ConnectionId, text);
    }

    // ===== Задание 5: приватные сообщения =====

    public async Task SendPrivate(string targetConnectionId, string text)
    {
        await Clients.Client(targetConnectionId).SendAsync("PrivateMessage", Context.ConnectionId, text);
        await Clients.Caller.SendAsync("PrivateSent", targetConnectionId, text);
    }

    // ===== Доп. (лёгкий): «Печатает…» =====

    public async Task Typing(string room)
    {
        if (string.IsNullOrWhiteSpace(room)) return;

        await Clients.OthersInGroup(room).SendAsync("UserTyping", Context.ConnectionId);
    }

    // ===== Доп. (сложный): стриминг случайных чисел =====

    public async IAsyncEnumerable<int> RandomStream(
        int maxValue,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (maxValue < 1) maxValue = 100;
        var rnd = new Random();

        while (!cancellationToken.IsCancellationRequested)
        {
            yield return rnd.Next(0, maxValue + 1);

            try
            {
                await Task.Delay(500, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                yield break;   // тихо завершаем поток при отмене/отключении
            }
        }
    }
}
