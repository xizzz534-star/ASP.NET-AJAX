# 03 · Dashboard: Razor-компоненты

> Дашборд, который демонстрирует возможности Razor: layouts, секции, partial, шаблонные делегаты и ViewComponent.

| | |
| --- | --- |
| Модель | ASP.NET Core MVC + Razor |
| Платформа | .NET 8 |
| Данные | singleton-репозиторий в памяти |
| Проект | [`DashboardAdmin.csproj`](DashboardAdmin.csproj) |
| Адрес | <http://localhost:5000> |

## Что реализовано

- **Два layout’а** — `_AppLayout` для экрана и `_PrintLayout` для печати. Переключение выполняет `_ViewStart.cshtml` по `ViewData["Mode"]`, без дублирования представления.
- **Секции** — `@section PageHeader` и `@section Actions`; в печатном режиме кнопка «Печать» скрывается.
- **ViewData / ViewBag** — заголовок, период отчёта и валюта приходят из контроллера.
- **Локальные функции** — `@functions` с `GetTrendLabel`, `GetAverage` и классификацией значения.
- **Partial** — типизированный `_DashboardCard.cshtml` для чётных карточек.
- **Шаблонные делегаты** — `Func<DashboardCard, IHtmlContent>` и `Func<IEnumerable<DashboardCard>, IHtmlContent>` с синтаксисом `@<div>…</div>`: карточки и сводка собираются прямо в представлении, без отдельного файла.
- **ViewComponent** — `TrendSummaryViewComponent` группирует карточки по тренду и считает количество и сумму.
- **Печатная версия** — `/Dashboard/Print`: отдельный layout без навигации и подвала.
- **Репозиторий** — `IDashboardRepository` → `InMemoryDashboardRepository`, зарегистрирован как singleton; шесть показателей с разными единицами, трендами и отрицательным значением.

## Структура

```text
03-dashboard-razor/
├── Controllers/DashboardController.cs   # Index + Print
├── Models/
│   ├── DashboardCard.cs
│   └── DashboardViewModel.cs
├── Services/
│   ├── IDashboardRepository.cs
│   └── InMemoryDashboardRepository.cs
├── ViewComponents/
│   └── TrendSummaryViewComponent.cs
├── Views/
│   ├── Dashboard/Index.cshtml
│   ├── Shared/_AppLayout.cshtml
│   ├── Shared/_PrintLayout.cshtml
│   ├── Shared/_Layout.cshtml
│   ├── Shared/_DashboardCard.cshtml
│   ├── Shared/Components/TrendSummary/Default.cshtml
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── wwwroot/css/site.css
├── Program.cs
└── DashboardAdmin.csproj
```

## Запуск

Из корня репозитория:

```bash
dotnet run --project labs/03-dashboard-razor
```

Или из этой папки:

```bash
dotnet run
```

Откройте адрес из вывода команды — обычно <http://localhost:5000>. Печатная версия: `/Dashboard/Print`.

> Порт `5000` также использует LiveMonitor (04). Запускайте проекты по очереди или укажите свой порт: `dotnet run --urls http://localhost:5200`.

## Чему учит

| Механика | Файл |
| --- | --- |
| Layout и `_ViewStart` | `Views/_ViewStart.cshtml`, `Shared/_AppLayout.cshtml` |
| Секции | `Views/Dashboard/Index.cshtml` |
| `ViewData` / `ViewBag` | `DashboardController.Index` |
| Partial | `Shared/_DashboardCard.cshtml` |
| Шаблонные делегаты `Func<T, IHtmlContent>` | `Views/Dashboard/Index.cshtml` |
| ViewComponent | `ViewComponents/TrendSummaryViewComponent.cs` |
| DI и singleton | `Program.cs` |
| Печатное представление | `Shared/_PrintLayout.cshtml` |

---

[← Предыдущая: Vitrina](../02-vitrina-mvc/) · [К общему README](../../README.md) · [Следующая: LiveMonitor →](../04-livemonitor-signalr/)
