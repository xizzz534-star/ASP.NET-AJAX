# 06 · SecureTodo: безопасный To-Do

> Razor Pages на Identity с двухфакторным входом, JWT-ротацией и аккуратным AJAX под защитой CSRF.

| | |
| --- | --- |
| Модель | Razor Pages + Web API |
| Платформа | .NET 8 |
| Хранилище | EF Core + SQLite (`todo.db`) |
| Аутентификация | Identity cookie, 2FA, JWT + refresh |
| Frontend | Razor, vanilla JS, fetch |
| Solution | [`SecureTodo.sln`](SecureTodo.sln) |
| Адрес | <https://localhost:7080> |

## Что реализовано

- **Razor Pages на Identity** — регистрация, вход, выход, профиль, роли.
- **Двухфакторная аутентификация** — включение в `/Profile`, QR-код для приложения-аутентификатора генерируется через QRCoder, вход через `/LoginWith2fa`.
- **JWT + refresh-токены**:
  - access-токен на 60 минут, refresh — на 7 дней;
  - ротация при обновлении: старый refresh помечается отозванным и связывается с новым;
  - `/api/auth/logout` отзывает текущий токен, `/api/auth/logout-all` — все сессии пользователя.
- **Политика `CanEditTask`** — resource-based доступ: владелец задачи или администратор.
- **Роли и зоны** — `/Admin` только для `Admin` (смена ролей), `/AuthorArea` только для `Author`.
- **CSRF** — глобальный `AutoValidateAntiforgeryToken`, заголовок `X-CSRF-TOKEN` для AJAX, токен в `<meta name="csrftoken">`.
- **AJAX-клиент** — `api-client.js` автоматически обновляет access-токен при `401` и повторяет запрос; при неудаче — редирект на вход.
- **Swagger** — документация API в режиме Development.
- **Security-заголовки** — CSP, `X-Frame-Options`, `Referrer-Policy`.
- **Seed** — база, роли и администратор создаются при старте.

## Демо-доступ

| Роль | E-mail | Пароль |
| --- | --- | --- |
| Admin | `admin@todo.com` | `Admin123!` |

Остальные пользователи регистрируются через `/Register` и получают роль `User`. Роль можно повысить в `/Admin`.

## Структура

```text
06-secure-todo/
├── SecureTodo.sln
└── SecureTodo/
    ├── Controllers/
    │   ├── AuthApiController.cs     # login / refresh / logout / logout-all
    │   └── TasksApiController.cs    # JWT CRUD задач
    ├── Data/
    │   ├── AppDbContext.cs
    │   └── DbSeeder.cs
    ├── Models/
    │   ├── AppUser.cs · RefreshToken.cs
    │   ├── TaskItem.cs · TaskInput.cs
    │   └── ApiDtos.cs
    ├── Pages/
    │   ├── Index.cshtml             # список задач + AJAX «выполнено»
    │   ├── Tasks/                   # Create, Edit, Index
    │   ├── Login.cshtml · LoginWith2fa.cshtml
    │   ├── Register.cshtml · Logout.cshtml · Profile.cshtml
    │   ├── Admin/Index.cshtml
    │   └── AuthorArea.cshtml
    ├── Security/
    │   ├── CanEditTaskRequirement.cs
    │   ├── CanEditTaskHandler.cs
    │   └── ClaimsPrincipalExtensions.cs
    ├── Services/
    │   ├── JwtSettings.cs
    │   └── TokenService.cs          # выпуск, ротация, отзыв токенов
    ├── wwwroot/js/
    │   ├── api-client.js            # auto-refresh при 401
    │   └── site.js                  # AJAX + X-CSRF-TOKEN
    ├── Program.cs
    ├── requests.http
    └── appsettings.json
```

## Запуск

```bash
dotnet run --project labs/06-secure-todo/SecureTodo
```

Откройте <https://localhost:7080>, войдите как `admin@todo.com` / `Admin123!`. HTTP-адрес — <http://localhost:5080>.

## Что проверить

1. **2FA.** `/Profile` → «Включить 2FA» → отсканируйте QR-код → введите код. При следующем входе появится `/LoginWith2fa`.
2. **Роли.** Зарегистрируйте пользователя, затем в `/Admin` смените роль на `Author` — откроется `/AuthorArea`.
3. **Права на задачу.** Пользователь может редактировать только свои задачи; админ — любые.
4. **AJAX + CSRF.** На главной нажмите «Выполнено»: запрос уходит с `X-CSRF-TOKEN`. Уберите заголовок в DevTools — получите `400`.
5. **Refresh-токены.** Получите токены через `/api/auth/login`, дождитесь истечения access-токена или вызовите `/api/auth/refresh`; старый refresh больше недействителен.

```bash
# Логин и получение пары токенов
curl -k -X POST https://localhost:7080/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@todo.com","password":"Admin123!"}'

# Обновление пары
curl -k -X POST https://localhost:7080/api/auth/refresh \
  -H 'Content-Type: application/json' \
  -d '{"refreshToken":"<refresh-token>"}'
```

Готовые запросы также лежат в [`requests.http`](SecureTodo/requests.http).

## Чему учит

- Razor Pages + Identity в одном приложении с API;
- двухфакторный вход и QR-настройка аутентификатора;
- жизненный цикл refresh-токенов: выпуск, ротация, отзыв;
- resource-based авторизация на уровне операции;
- антифорджери для форм и AJAX;
- автоматическое обновление токена на клиенте;
- CSP и security-заголовки.

---

[← Предыдущая: SecurityDemo](../05-security-demo/) · [К общему README](../../README.md) · [Следующая: TaskFlow API →](../07-taskflow-api/)
