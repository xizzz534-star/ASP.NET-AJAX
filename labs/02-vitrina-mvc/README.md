# 02 · Vitrina: витрина товаров

> Учебный интернет-магазин на ASP.NET Core MVC: каталог, фильтры, корзина в сессии и админка с CRUD.

| | |
| --- | --- |
| Модель | ASP.NET Core MVC |
| Платформа | .NET 8 |
| Хранилище | in-memory репозиторий |
| Frontend | Razor, Bootstrap 5, собственный CSS/JS |
| Solution | [`Vitrina.sln`](Vitrina.sln) |
| Адрес | <https://localhost:7100> |

## Что реализовано

- **Каталог** из девяти товаров с SVG-иллюстрациями, ценами в `ru-RU` и серверной фильтрацией по тегу: `/Catalog?tag=Книги`.
- **Корзина в сессии** — товары хранятся как JSON `Dictionary<int, int>`, количество ограничено остатком, поддерживаются добавление, удаление и очистка.
- **Оформление заказа** — `POST /Cart/Confirm` очищает корзину, показывает уведомление и ведёт на страницу благодарности.
- **Админ-панель** — список товаров, создание, редактирование и удаление: `/Admin`.
- **Валидация** — `DataAnnotations` на модели `Product`: обязательные поля, длины, диапазоны цены и остатка.
- **Антифорджери** — `[ValidateAntiForgeryToken]` на всех изменяющих POST-запросах.
- **Уведомления** — `TempData` + partial `_AlertPartial` с автоматическим скрытием.
- **Скидки и метки** — старая цена, процент скидки, «ХИТ», «Нет в наличии», подсветка карточек.
- **Бандлинг** — `BuildBundlerMinifier` собирает `site.css` и `site.js` по `bundleconfig.json` при сборке.
- **Локализация** — `RequestLocalization` с культурой `ru-RU`, поэтому цены выводятся как `74 990,00 ₽`.

## Структура

```text
02-vitrina-mvc/
├── Controllers/
│   ├── CatalogController.cs   # каталог и фильтр по тегу
│   ├── CartController.cs      # корзина в сессии, оформление
│   └── AdminController.cs     # CRUD товаров
├── Models/
│   ├── Product.cs             # модель + DataAnnotations
│   └── ViewModels.cs          # каталог, корзина, алерты
├── Services/
│   └── ProductRepository.cs   # учебное хранилище в памяти
├── Views/
│   ├── Catalog/ · Cart/ · Admin/
│   └── Shared/_Layout.cshtml, _AlertPartial.cshtml
├── wwwroot/                   # css, js, svg-картинки, bootstrap
├── Program.cs
└── Vitrina.sln
```

## Запуск

Из корня репозитория:

```bash
dotnet run --project labs/02-vitrina-mvc
```

Или из этой папки:

```bash
dotnet run
```

Откройте <https://localhost:7100>. HTTP-адрес — <http://localhost:5100>.

> Порт `7100` также использует SecurityDemo (05). Если оба проекта нужны одновременно, задайте другой порт: `dotnet run --urls https://localhost:7200`.

## Маршруты

| Метод | Адрес | Назначение |
| --- | --- | --- |
| `GET` | `/` или `/Catalog` | каталог |
| `GET` | `/Catalog?tag=Книги` | фильтр по категории |
| `GET` | `/Cart` | корзина |
| `POST` | `/Cart/Add` | добавить товар |
| `POST` | `/Cart/Remove` | убрать товар |
| `POST` | `/Cart/Confirm` | оформить заказ |
| `GET` | `/Admin` | список товаров (учебная админка без авторизации) |
| `GET/POST` | `/Admin/Create`, `/Admin/Edit/{id}`, `/Admin/Delete/{id}` | CRUD |

## Чему учит

- разделение на контроллеры, модели, представления и сервис-репозиторий;
- работа с сессией и сериализацией состояния;
- серверная фильтрация и генерация ссылок через tag helpers;
- валидация модели и сохранение введённых значений при ошибке;
- антифорджери и безопасные POST-сценарии;
- локализация и форматирование валюты.

---

[← Предыдущая: Web Forms](../01-webforms-basics/) · [К общему README](../../README.md) · [Следующая: Dashboard →](../03-dashboard-razor/)
