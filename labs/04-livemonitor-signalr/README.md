# 04 · LiveMonitor: реальное время на SignalR

> Центр мониторинга с комнатами, приватными сообщениями, онлайн-счётчиком и автоматическим переподключением.

| | |
| --- | --- |
| Модель | ASP.NET Core SignalR |
| Платформа | .NET 8 |
| Клиент | HTML + чистый JavaScript |
| Solution | [`LiveMonitor.sln`](LiveMonitor.sln) |
| Адрес | <http://localhost:5000> |
| Хаб | `/monitorHub` |

## Возможности

- **Широковещание** — сообщение всем подключённым клиентам.
- **Комнаты** — `JoinRoom`, `LeaveRoom`, `SendToRoom`: сообщения получает только группа.
- **Приватные сообщения** — адресная отправка по `connectionId`, отправитель видит подтверждение.
- **Индикатор набора** — `Typing` рассылается остальным участникам комнаты.
- **Онлайн-состояние** — singleton `ConnectionTracker` хранит `connectionId → комната` и через `IHubContext` рассылает счётчик и список пользователей.
- **Переподключение** — клиент использует `withAutomaticReconnect([0, 2000, 5000, 10000, 30000])`; после восстановления связи комната подключается заново.
- **Стриминг** — `IAsyncEnumerable<int>` отдаёт случайные числа каждые 500 мс; поток аккуратно завершается по `CancellationToken`.
- **Внешние события** — HTTP POST `/api/system`, `/api/room-notify`, `/api/private` отправляют уведомления через хаб.
- **Журнал событий** — все подключения, сообщения и системные уведомления видны в ленте.

## Структура

```text
04-livemonitor-signalr/
├── Program.cs                     # SignalR, CORS, статика, HTTP-эндпоинты
├── Hubs/MonitorHub.cs             # хаб: комнаты, приватные сообщения, стриминг
├── Services/ConnectionTracker.cs  # singleton-состояние подключений
├── wwwroot/index.html             # клиент на чистом JS
├── Properties/launchSettings.json
└── LiveMonitor.sln
```

## Запуск

```bash
dotnet run --project labs/04-livemonitor-signalr
```

Откройте <http://localhost:5000> в двух-трёх вкладках.

> Порт `5000` также использует Dashboard (03). Если нужны оба — задайте другой порт: `dotnet run --urls http://localhost:5300`.

## Сценарий проверки

1. **Комнаты.** В первой вкладке войдите в комнату `sales`, во второй — в `support`. Отправьте сообщение в комнату: его увидит только участник этой комнаты.
2. **Приватно.** Скопируйте `connectionId` из списка пользователей и отправьте адресное сообщение.
3. **Онлайн-счётчик.** Закройте вкладку — число участников уменьшится.
4. **Переподключение.** DevTools → Network → Offline. Клиент покажет «Переподключение…», после Online — «Подключено», комната восстановится.
5. **Стриминг.** Запустите поток случайных чисел и остановите его кнопкой.
6. **HTTP POST.** Нажмите «Системное уведомление» или отправьте запрос вручную:

```bash
curl -X POST http://localhost:5000/api/system \
  -H 'Content-Type: application/json' \
  -d '{"text":"Плановые работы через 10 минут"}'
```

## Чему учит

- жизненный цикл подключения SignalR (`OnConnectedAsync` / `OnDisconnectedAsync`);
- `Clients.All`, `Clients.Others`, `Clients.Group`, `Clients.Client`;
- управление состоянием через singleton и `IHubContext`;
- восстановление группы после reconnect;
- стриминг сервер → клиент через `IAsyncEnumerable`;
- интеграция хаба с обычными HTTP-эндпоинтами.

---

[← Предыдущая: Dashboard](../03-dashboard-razor/) · [К общему README](../../README.md) · [Следующая: SecurityDemo →](../05-security-demo/)
