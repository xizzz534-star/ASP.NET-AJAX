# 07 · TaskFlow: Web API

> REST API для проектов, задач и комментариев: версионирование v1/v2, пагинация, идемпотентность и `ProblemDetails`.

| | |
| --- | --- |
| Модель | ASP.NET Core Web API |
| Платформа | .NET 8 |
| Хранилище | EF Core + SQLite (`taskflow.db`) |
| Документация | Swagger / OpenAPI по версиям |
| Solution | [`TaskFlowApi.sln`](TaskFlowApi.sln) |
| Адрес | <https://localhost:7001/swagger> |

## Что реализовано

- **Версионирование API** через сегмент URL (`Asp.Versioning`):
  - v1 — базовый контракт, помечен `Deprecated`;
  - v2 — приоритеты, пагинация, фильтры, сортировка, поиск;
  - отдельный Swagger-документ для каждой версии.
- **Пагинация и выборка** — `page`, `pageSize` (1–50), `status`, `priority`, `sortBy`, `sortDir`, `search`; ответ `PagedResult<T>` с `totalCount`.
- **Идемпотентное создание** — `POST /api/v2/tasks` требует заголовок `X-Idempotency-Key` (GUID). Повтор с тем же ключом и телом возвращает сохранённый ответ с `Idempotency-Replayed: true`, повтор с другим телом — `409 Conflict`.
- **Глобальная обработка ошибок** — `GlobalExceptionHandler`, `NotFoundException` → `404`, `BusinessRuleException` → `400`, ответы в формате `ProblemDetails`.
- **Валидация** — `DataAnnotations`, собственный атрибут `FutureDate` (срок не в прошлом), проверка существования проекта и исполнителя.
- **DTO и маппинг** — отдельные контракты для v1 и v2, проекции EF Core без загрузки лишних полей.
- **Связи** — проект → задачи → комментарии; каскадное удаление.
- **Swagger** — XML-комментарии, описания кодов ответов, enum’ы строками.
- **CORS** — политика `Frontend` для `http://localhost:3000`.
- **Seed** — база создаётся и наполняется при первом запуске.

## Структура

```text
07-taskflow-api/
├── TaskFlowApi.sln
└── TaskFlowApi/
    ├── Controllers/
    │   ├── ProjectsController.cs
    │   ├── TasksController.cs       # v1 (deprecated)
    │   ├── TasksV2Controller.cs     # v2: пагинация, приоритеты
    │   └── CommentsController.cs
    ├── DTOs/
    │   ├── ProjectDtos.cs · TaskDtos.cs
    │   ├── CommentDtos.cs · PagedResult.cs
    ├── Entities/
    │   ├── Project.cs · TaskItem.cs · Comment.cs
    │   ├── AppUser.cs · IdempotencyRecord.cs · Enums.cs
    ├── Data/AppDbContext.cs
    ├── Exceptions/
    │   ├── GlobalExceptionHandler.cs
    │   ├── NotFoundException.cs
    │   └── BusinessRuleException.cs
    ├── Mapping/MappingExtensions.cs
    ├── Middleware/IdempotencyMiddleware.cs
    ├── Validation/FutureDateAttribute.cs
    ├── ConfigureSwaggerOptions.cs
    ├── Program.cs
    ├── TaskFlowApi.http
    └── appsettings.json
```

## Запуск

```bash
dotnet run --project labs/07-taskflow-api/TaskFlowApi
```

Swagger: <https://localhost:7001/swagger>. HTTP-адрес — <http://localhost:5001>.

Готовые запросы — в [`TaskFlowApi.http`](TaskFlowApi/TaskFlowApi.http). База `taskflow.db` создаётся рядом с `.csproj`; для сброса остановите приложение и удалите файл.

## Эндпоинты

| Метод | Адрес | Назначение |
| --- | --- | --- |
| `GET` | `/api/v1/tasks` | все задачи (v1) |
| `GET` | `/api/v1/tasks/{id}` | задача по id |
| `POST` | `/api/v1/tasks` | создать задачу |
| `PUT` | `/api/v1/tasks/{id}` | обновить задачу |
| `DELETE` | `/api/v1/tasks/{id}` | удалить задачу |
| `GET` | `/api/v2/tasks` | пагинация, фильтры, сортировка, поиск |
| `GET` | `/api/v2/tasks/{id}` | задача по id |
| `POST` | `/api/v2/tasks` | создать задачу (нужен `X-Idempotency-Key`) |
| `PUT` | `/api/v2/tasks/{id}` | обновить задачу |
| `DELETE` | `/api/v2/tasks/{id}` | удалить задачу |
| `GET` | `/api/v{1\|2}/tasks/{taskId}/comments` | комментарии задачи |
| `POST` | `/api/v{1\|2}/tasks/{taskId}/comments` | добавить комментарий |
| `DELETE` | `/api/v{1\|2}/comments/{id}` | удалить комментарий |
| `GET/POST/PUT/DELETE` | `/api/v{1\|2}/projects` | CRUD проектов |

## Примеры

```bash
# Задачи v2: страница, фильтр и поиск
curl -k 'https://localhost:7001/api/v2/tasks?page=1&pageSize=10&status=ToDo&search=отчёт'

# Создание с ключом идемпотентности
curl -k -X POST https://localhost:7001/api/v2/tasks \
  -H 'Content-Type: application/json' \
  -H 'X-Idempotency-Key: 6f1c2a3e-8b7d-4c1a-9e2f-1d3c4b5a6e7f' \
  -d '{"projectId":1,"title":"Подготовить отчёт","priority":"High"}'

# Повтор того же запроса вернёт сохранённый ответ и заголовок Idempotency-Replayed: true
```

## Чему учит

- проектирование контракта API и версионирование без ломающих изменений;
- DTO vs сущности, проекции и маппинг;
- пагинация, фильтрация, сортировка и поиск на стороне EF Core;
- идемпотентность записи и защита от дублей;
- единый формат ошибок через `ProblemDetails`;
- кастомная валидация и понятные ответы `400/404/409`;
- документирование через Swagger и XML-комментарии;
- CORS и конфигурация конвейера.

---

[← Предыдущая: SecureTodo](../06-secure-todo/) · [К общему README](../../README.md)
