# Secure Todo — безопасный Todo-менеджер (ASP.NET Core 8, Razor Pages)

## Запуск
1. Откройте `SecureTodo.sln` в Visual Studio 2022 (нужен .NET 8 SDK).
2. F5 (профиль `https`, адрес https://localhost:7080). БД SQLite (`todo.db`) создаётся сама, роли и админ — тоже.
3. Если меняли модели — удалите файл `todo.db` и запустите снова.

## Учётные записи
- Админ: `admin@todo.com` / `Admin123!`
- Остальные — через /Register (получают роль User).

## Адреса
- `/` главная, `/Register`, `/Login`, `/Profile` (2FA)
- `/tasks`, `/tasks/create`, `/tasks/edit/{id}`
- `/admin` — только Admin (смена ролей), `/AuthorArea` — только Author
- `/swagger` — Swagger (в Development), `requests.http` — запросы к API

## Что где
- Program.cs — Identity, cookie + JWT, политика CanEditTask, antiforgery, Swagger, security headers, seed
- Security/ — CanEditTaskRequirement и CanEditTaskHandler
- Controllers/ — AuthApiController (login/refresh/logout/logout-all), TasksApiController
- Services/TokenService.cs — выпуск JWT, refresh-токены, ротация, отзыв
- Pages/ — Razor Pages; wwwroot/js — AJAX с X-CSRF-TOKEN и клиент с авто-refresh
