# 05 · SecurityDemo: аутентификация и авторизация

> Полигон по безопасности ASP.NET Core: Identity, cookie + JWT, роли, claims и resource-based политики.

| | |
| --- | --- |
| Модель | ASP.NET Core MVC + Web API |
| Платформа | .NET 8 |
| Хранилище | EF Core + SQLite (`securitydemo.db`) |
| Аутентификация | Identity cookie + JWT Bearer |
| Solution | [`SecurityDemo.sln`](SecurityDemo.sln) |
| Адрес | <https://localhost:7100> |

## Что реализовано

- **Две схемы аутентификации** — cookie для MVC-страниц и JWT Bearer для API.
- **ASP.NET Core Identity** — пользователи, роли, хеширование паролей, уникальный e-mail.
- **Роли** — `Admin`, `Author`, `User`.
- **Политики авторизации**:
  - `RequireAdmin` — только администратор;
  - `MinimumAge` — требует claim `Age` со значением 18+;
  - `CanEditTask` — resource-based политика: редактировать задачу может владелец или админ.
- **Блокировка** — 5 неудачных входов → 15 минут блокировки.
- **Cookie** — `HttpOnly`, `SameSite=Lax`.
- **Защита** — антифорджери в MVC, security-заголовки (`Content-Security-Policy`, `X-Frame-Options: DENY`, `Referrer-Policy`).
- **API** — `POST /api/auth/login` выдаёт JWT, `GET /api/tasks` защищён `[Authorize(AuthenticationSchemes = JwtBearerDefaults...)]`.
- **Админка** — смена ролей пользователей; security stamp проверяется сразу, поэтому роль применяется без перелогина.
- **Seed** — база, роли и тестовые пользователи создаются при старте.

## Демо-аккаунты

| E-mail | Пароль | Роль | Возраст |
| --- | --- | --- | --- |
| `admin@demo.com` | `Admin123` | Admin | 30 |
| `author@demo.com` | `Author123` | Author | 25 |
| `user@demo.com` | `User1234` | User | 16 |

## Структура

```text
05-security-demo/
├── SecurityDemo.sln
└── SecurityDemo/
    ├── Authorization/
    │   ├── CanEditTaskRequirement.cs
    │   └── CanEditTaskHandler.cs
    ├── Controllers/
    │   ├── AccountController.cs     # login / register / logout
    │   ├── AdminController.cs       # роли, только Admin
    │   ├── HomeController.cs        # профиль, Restricted (18+)
    │   ├── TaskController.cs        # MVC CRUD задач
    │   ├── AuthApiController.cs     # выдача JWT
    │   └── TasksApiController.cs    # защищённый API
    ├── Data/
    │   ├── AppDbContext.cs
    │   └── DbSeeder.cs
    ├── Models/ · ViewModels/
    ├── Views/
    ├── Program.cs
    ├── SecurityDemo.http            # готовые запросы к API
    └── appsettings.json
```

## Запуск

```bash
dotnet run --project labs/05-security-demo/SecurityDemo
```

Откройте <https://localhost:7100>, войдите под одним из аккаунтов. HTTP-адрес — <http://localhost:5100>.

> Порт `7100` также использует Vitrina (02). При необходимости: `dotnet run --project ... --urls https://localhost:7200`.

## Что проверить

1. **Роли.** Войдите как `user@demo.com` — `/Admin` вернёт `403`. Войдите как админ — откроется список пользователей и смена ролей.
2. **Политика возраста.** `/Home/Restricted` доступен только с claim `Age >= 18`: `user@demo.com` (16 лет) получит отказ.
3. **Resource-based политика.** Автор может редактировать только свои задачи; админ — любые.
4. **JWT.** Выполните запросы из `SecurityDemo/SecurityDemo.http`: логин → токен → `GET /api/tasks`. Без токена — `401`.
5. **Блокировка.** Пять раз введите неверный пароль — аккаунт заблокируется на 15 минут.

```http
POST https://localhost:7100/api/auth/login
Content-Type: application/json

{ "email": "admin@demo.com", "password": "Admin123" }
```

```bash
curl -k -X POST https://localhost:7100/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@demo.com","password":"Admin123"}'
```

## Чему учит

- различие аутентификации и авторизации;
- несколько схем аутентификации в одном приложении;
- роли vs claims vs политики;
- `AuthorizationHandler` и `IAuthorizationRequirement` для доступа к конкретному ресурсу;
- безопасные cookie и блокировка перебора;
- выдача и валидация JWT;
- security-заголовки как часть конвейера.

---

[← Предыдущая: LiveMonitor](../04-livemonitor-signalr/) · [К общему README](../../README.md) · [Следующая: SecureTodo →](../06-secure-todo/)
