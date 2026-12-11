<div align="center">
  <img src="docs/banner.svg" alt="ASP.NET Core — учебный архив" width="100%" />

  <h1>ASP.NET Core · учебный архив</h1>

  <p><strong>Семь самостоятельных проектов: от классических Web Forms до защищённого Web API с версионированием.</strong></p>

  <p>
    <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white" />
    <img alt="C#" src="https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white" />
    <img alt="ASP.NET Core" src="https://img.shields.io/badge/ASP.NET%20Core-8-512BD4?logo=dotnet&logoColor=white" />
    <img alt="EF Core" src="https://img.shields.io/badge/EF%20Core-8-512BD4" />
    <img alt="SQLite" src="https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white" />
    <img alt="SignalR" src="https://img.shields.io/badge/SignalR-realtime-512BD4" />
    <img alt="License" src="https://img.shields.io/badge/license-MIT-c9a227" />
  </p>
</div>

---

## Что это

Репозиторий собирает пройденный материал по ASP.NET: практические работы, домашние задания и мини-проекты. Каждый проект лежит в отдельной папке, имеет собственный solution и README, запускается независимо и не тянет за собой остальные.

Маршрут получился естественным — от формы с postback и `ViewState` до многослойного API с идемпотентностью, JWT-ротацией и политиками авторизации.

| № | Папка | Модель ASP.NET | Тема | Ключевые технологии |
| :-: | --- | --- | --- | --- |
| 01 | [Web Forms: основы](labs/01-webforms-basics/) | Web Forms | postback, `ViewState`, жизненный цикл страницы | .NET Framework, C#, ASP.NET Web Forms |
| 02 | [Vitrina: витрина товаров](labs/02-vitrina-mvc/) | MVC | каталог, фильтры, корзина в сессии, CRUD | ASP.NET Core MVC, Session, DataAnnotations |
| 03 | [Dashboard: Razor-компоненты](labs/03-dashboard-razor/) | MVC + Razor | layouts, partial, шаблонные делегаты, ViewComponent | Razor, ViewData/ViewBag, BundlerMinifier |
| 04 | [LiveMonitor: реальное время](labs/04-livemonitor-signalr/) | SignalR | комнаты, приватные сообщения, переподключение | SignalR, WebSocket, чистый JS |
| 05 | [SecurityDemo: аутентификация](labs/05-security-demo/) | MVC + Web API | Identity, JWT, роли, политики, lockout | Identity, JWT Bearer, EF Core, SQLite |
| 06 | [SecureTodo: безопасный To-Do](labs/06-secure-todo/) | Razor Pages + API | 2FA, refresh-токены, CSRF, resource-based policy | Identity, QRCoder, JWT, Swagger |
| 07 | [TaskFlow: Web API](labs/07-taskflow-api/) | Web API | версионирование, пагинация, идемпотентность, ошибки | EF Core, ApiVersioning, ProblemDetails, Swagger |

## Как проекты связаны

```mermaid
flowchart LR
    A["01 · Web Forms<br/>postback и ViewState"] --> B["02 · MVC<br/>витрина и корзина"]
    B --> C["03 · Razor<br/>layouts и компоненты"]
    C --> D["04 · SignalR<br/>живые соединения"]
    D --> E["05 · Identity + JWT<br/>роли и политики"]
    E --> F["06 · Razor Pages + 2FA<br/>refresh-токены и CSRF"]
    F --> G["07 · Web API v1/v2<br/>идемпотентность и Swagger"]
```

Каждый следующий проект добавляет один слой: маршрутизацию, представления, реальное время, аутентификацию, прикладную безопасность и контракт API. Вместе они покрывают основной стек современной ASP.NET-разработки.

## Быстрый старт

Нужен **.NET 8 SDK** и любая удобная среда: Visual Studio 2022 (17.8+), JetBrains Rider или VS Code с C# Dev Kit.

```bash
git clone https://github.com/xizzz534-star/ASP.NET-AJAX.git
cd ASP.NET-AJAX
dotnet --info
```

Дальше — любой проект отдельно. Например, API:

```bash
dotnet run --project labs/07-taskflow-api/TaskFlowApi
```

Или откройте нужный `.sln` в Visual Studio и нажмите **F5**.

| № | Запуск из корня репозитория | Адрес |
| :-: | --- | --- |
| 01 | открыть в Visual Studio на Windows | — |
| 02 | `dotnet run --project labs/02-vitrina-mvc` | <https://localhost:7100> |
| 03 | `dotnet run --project labs/03-dashboard-razor` | <http://localhost:5000> |
| 04 | `dotnet run --project labs/04-livemonitor-signalr` | <http://localhost:5000> |
| 05 | `dotnet run --project labs/05-security-demo/SecurityDemo` | <https://localhost:7100> |
| 06 | `dotnet run --project labs/06-secure-todo/SecureTodo` | <https://localhost:7080> |
| 07 | `dotnet run --project labs/07-taskflow-api/TaskFlowApi` | <https://localhost:7001/swagger> |

> **Порты могут пересекаться.** Пары 02/05 и 03/04 используют одинаковые адреса. Запускайте их по очереди или задайте свой порт:
> `dotnet run --project ... --urls https://localhost:7200`.

> **Проект 01** — классические Web Forms на .NET Framework: нужен Windows и Visual Studio с workload «ASP.NET и веб-разработка». Остальные шесть — кроссплатформенный ASP.NET Core 8.

## Демо-доступы

| Проект | Роль | E-mail | Пароль |
| --- | --- | --- | --- |
| 05 · SecurityDemo | Admin | `admin@demo.com` | `Admin123` |
| 05 · SecurityDemo | Author | `author@demo.com` | `Author123` |
| 05 · SecurityDemo | User | `user@demo.com` | `User1234` |
| 06 · SecureTodo | Admin | `admin@todo.com` | `Admin123!` |

В SecureTodo остальные пользователи создаются через `/Register` и получают роль `User`.

## Проекты

### 01 · Web Forms: основы

[`labs/01-webforms-basics`](labs/01-webforms-basics/) · ASP.NET Web Forms, C#, .NET Framework

Первая практическая работа — механика классического Web Forms без абстракций.

- форма приветствия с серверными контролами, postback и очисткой полей;
- журнал жизненного цикла: `Page_Init` → `Page_Load` → `Page_PreRender` → `Page_Unload`;
- демонстрация `ViewState`: данные переживают round-trip, привязка `GridView` выполняется только при первой загрузке;
- мини-калькулятор с обработкой деления на ноль;
- отчёт по работе — `ПР1_отчет.docx` рядом с исходниками.

Исходники — `Default.aspx` и `Default.aspx.cs` для проекта `WebFormsDemo`. В архиве нет `.csproj`, поэтому файлы нужно добавить в пустой Web Forms-проект или открыть папку как веб-сайт.

### 02 · Vitrina: витрина товаров

[`labs/02-vitrina-mvc`](labs/02-vitrina-mvc/) · ASP.NET Core MVC, Session, Bootstrap

Небольшой интернет-магазин с полноценным циклом покупки.

- каталог с серверной фильтрацией по категориям и русской культурой цен;
- корзина в сессии: количество ограничено остатком, есть удаление и очистка;
- админка с созданием, редактированием и удалением товаров;
- валидация моделей через `DataAnnotations`, антифорджери на всех POST-запросах;
- уведомления через `TempData` и partial, скидки, бейджи «хит» и «нет в наличии»;
- минификация и бандлинг CSS/JS на сборке (`BuildBundlerMinifier`).

### 03 · Dashboard: Razor-компоненты

[`labs/03-dashboard-razor`](labs/03-dashboard-razor/) · ASP.NET Core MVC, Razor

Учебный дашборд, собранный вокруг возможностей Razor, а не вокруг базы данных.

- два layout’а: обычный `_AppLayout` и печатный `_PrintLayout`, переключение через `_ViewStart` и `ViewData["Mode"]`;
- секции, `ViewData`, `ViewBag`, локальные функции `@functions`;
- типизированный partial `_DashboardCard` и шаблонные делегаты `Func<T, IHtmlContent>`;
- ViewComponent `TrendSummary` — группировка карточек по тренду;
- печатная версия отчёта `/Dashboard/Print`;
- репозиторий зарегистрирован как singleton и отдаёт шесть показателей.

### 04 · LiveMonitor: реальное время

[`labs/04-livemonitor-signalr`](labs/04-livemonitor-signalr/) · ASP.NET Core SignalR, JavaScript

Центр мониторинга, который показывает, что вообще умеет SignalR.

- широковещательные сообщения, комнаты, вход/выход и адресные приватные сообщения;
- индикатор «печатает…» через `Clients.OthersInGroup`;
- singleton `ConnectionTracker` хранит `connectionId → комната` и рассылает онлайн-счётчик и список участников;
- автоматическое переподключение и восстановление комнаты после обрыва;
- стриминг случайных чисел через `IAsyncEnumerable`;
- внешние уведомления через HTTP POST: `/api/system`, `/api/room-notify`, `/api/private`.

Откройте две-три вкладки — и проверяйте комнаты, приватные сообщения и переподключение (DevTools → Network → Offline → Online).

### 05 · SecurityDemo: аутентификация и авторизация

[`labs/05-security-demo`](labs/05-security-demo/) · ASP.NET Core Identity, JWT, EF Core

Полигон для тем безопасности: кто ты и что тебе можно.

- Identity с cookie-схемой и JWT Bearer как второй схемой аутентификации;
- роли `Admin` / `Author` / `User`;
- политики `RequireAdmin`, `MinimumAge` и resource-based `CanEditTask` с собственным `AuthorizationHandler`;
- блокировка после пяти неудачных попыток на 15 минут;
- антифорджери, `HttpOnly` / `SameSite` cookie, security-заголовки;
- EF Core + SQLite, пользователи и роли создаются при старте.

### 06 · SecureTodo: безопасный To-Do

[`labs/06-secure-todo`](labs/06-secure-todo/) · Razor Pages + Web API, Identity, JWT

Самый близкий к продакшену проект: полноценная аутентификация и аккуратный AJAX.

- Razor Pages на Identity, двухфакторный вход с QR-кодом (QRCoder);
- JWT access-токены и refresh-токены с ротацией, отзывом и «выходом со всех устройств»;
- политика `CanEditTask`: владелец или администратор;
- глобальная антифорджери-валидация и AJAX-клиент с заголовком `X-CSRF-TOKEN`;
- автоматическое обновление access-токена на клиенте;
- админка со сменой ролей, отдельная зона `Author`, Swagger и CSP-заголовки.

### 07 · TaskFlow: Web API

[`labs/07-taskflow-api`](labs/07-taskflow-api/) · ASP.NET Core Web API, EF Core, Swagger

Финальный проект — REST API с версионированием и взрослой обработкой ошибок.

- API v1 (помечен устаревшим) и v2 с пагинацией, фильтрами, сортировкой и поиском;
- версионирование через сегмент URL и отдельный Swagger для каждой версии;
- DTO, маппинг, XML-документация, enum’ы строками;
- идемпотентное создание задач по заголовку `X-Idempotency-Key` с защитой от повторного использования ключа с другим телом;
- глобальный обработчик исключений и `ProblemDetails` вместо стектрейсов;
- собственный атрибут валидации `FutureDate`, EF Core + SQLite, seed-данные;
- проекты, задачи и комментарии, CORS для локального фронтенда.

```bash
# Список задач v2
curl -k https://localhost:7001/api/v2/tasks?page=1&pageSize=10&status=ToDo

# Создание задачи с ключом идемпотентности
curl -k -X POST https://localhost:7001/api/v2/tasks \
  -H 'Content-Type: application/json' \
  -H 'X-Idempotency-Key: 6f1c2a3e-8b7d-4c1a-9e2f-1d3c4b5a6e7f' \
  -d '{"projectId":1,"title":"Подготовить отчёт","priority":"High"}'
```

## Структура репозитория

```text
ASP.NET-AJAX/
├── docs/
│   └── banner.svg
├── labs/
│   ├── 01-webforms-basics/
│   │   ├── Default.aspx
│   │   ├── Default.aspx.cs
│   │   └── ПР1_отчет.docx
│   ├── 02-vitrina-mvc/
│   │   ├── Controllers/ · Models/ · Services/ · Views/ · wwwroot/
│   │   └── Vitrina.sln
│   ├── 03-dashboard-razor/
│   │   ├── ViewComponents/ · Views/ · wwwroot/
│   │   └── DashboardAdmin.csproj
│   ├── 04-livemonitor-signalr/
│   │   ├── Hubs/ · Services/ · wwwroot/
│   │   └── LiveMonitor.sln
│   ├── 05-security-demo/
│   │   └── SecurityDemo.sln
│   ├── 06-secure-todo/
│   │   └── SecureTodo.sln
│   └── 07-taskflow-api/
│       └── TaskFlowApi.sln
├── .gitignore
├── LICENSE
└── README.md
```

## Технологическая карта

| Тема | Где смотреть |
| --- | --- |
| Web Forms, postback, `ViewState`, жизненный цикл | 01 |
| MVC, маршрутизация, контроллеры и представления | 02, 03, 05 |
| Razor: layouts, секции, partial, шаблонные делегаты | 03 |
| ViewComponent и переиспользуемые фрагменты | 03 |
| Session, корзина, `TempData` | 02 |
| DataAnnotations и валидация форм | 02 |
| EF Core, SQLite, seed-данные | 05, 06, 07 |
| ASP.NET Core Identity, роли, claims | 05, 06 |
| Двухфакторная аутентификация | 06 |
| JWT, refresh-токены, ротация и отзыв | 05, 06 |
| Политики авторизации и resource-based handlers | 05, 06 |
| CSRF / антифорджери | 02, 05, 06 |
| Security-заголовки и CSP | 05, 06 |
| SignalR: хабы, группы, переподключение, стриминг | 04 |
| Web API, DTO, версионирование, Swagger | 05, 06, 07 |
| Пагинация, фильтрация, сортировка, поиск | 07 |
| Идемпотентность и `ProblemDetails` | 07 |

## Важно про безопасность

Проекты учебные: ключи JWT, тестовые пароли и строки подключения лежат в `appsettings.json` намеренно, чтобы всё запускалось одной командой. Для реального приложения их нужно вынести в user-secrets или переменные окружения, а базу — на нормальный сервер БД.

Файлы `*.db`, `bin/`, `obj/`, `.vs/` и локальные секреты исключены через `.gitignore`. SQLite-база создаётся автоматически при первом запуске; чтобы сбросить данные, остановите приложение и удалите файл базы рядом с `.csproj`.

## Лицензия

[MIT](LICENSE) © 2026 xizzz534-star

<div align="center">
  <sub>Учебный архив ASP.NET · 2026</sub>
</div>
