# 01 · Web Forms: основы

> Первая практическая работа: серверные контролы, postback, `ViewState` и жизненный цикл страницы.

| | |
| --- | --- |
| Модель | ASP.NET Web Forms |
| Платформа | .NET Framework 4.x |
| Язык | C# |
| Среда | Visual Studio 2022 на Windows |
| Файлы | [`Default.aspx`](Default.aspx), [`Default.aspx.cs`](Default.aspx.cs), [`ПР1_отчет.docx`](ПР1_отчет.docx) |

## Что реализовано

- **Форма приветствия** — `TextBox`, `Button`, `Label`; обработчик `btnOk_Click` формирует ответ, `btnClear_Click` очищает поля.
- **Жизненный цикл страницы** — в `Literal` последовательно выводятся `Page_Init`, `Page_Load`, `Page_PreRender`; видно, как события срабатывают при каждом round-trip.
- **ViewState** — `GridView` привязывается к данным только при `!IsPostBack`, поэтому таблица сохраняется между постбэками.
- **Мини-калькулятор** — четыре операции, разбор чисел и аккуратная обработка деления на ноль.
- **Отчёт** — `ПР1_отчет.docx` с описанием хода работы и результатами.

## Запуск

В архиве нет `.csproj`: это исходники страницы для проекта `WebFormsDemo`. Варианты запуска:

1. Создайте в Visual Studio пустой проект **ASP.NET Web Application (.NET Framework) → Web Forms**.
2. Добавьте `Default.aspx` и `Default.aspx.cs` в проект.
3. Убедитесь, что namespace и класс совпадают с `Inherits="WebFormsDemo._Default"`.
4. Нажмите **F5**.

Либо откройте папку как веб-сайт: **File → Open → Web Site** и укажите эту директорию.

> Web Forms не поддерживается в ASP.NET Core и не запускается на macOS/Linux. Для этой работы нужен Windows + Visual Studio.

## Чему учит

| Механика | Где смотреть |
| --- | --- |
| Серверные контролы и декларативная разметка | `Default.aspx` |
| Обработчики событий и code-behind | `Default.aspx.cs` |
| Postback и `IsPostBack` | `Page_Load` |
| `ViewState` | привязка `GridView` |
| Порядок событий страницы | `Page_Init` → `Page_Load` → `Page_PreRender` |
| Валидация ввода | `btnCalc_Click` |

---

[← К общему README](../../README.md) · [Следующая работа: Vitrina →](../02-vitrina-mvc/)
