# Voltage Regulator App

Веб-приложение для лабораторной работы по курсу ПОЭС.
**Вариант 19: Стабилизатор напряжения (линейный).**

## Используемые технологии

| Технология | Назначение |
|---|---|
| **C# / ASP.NET Core MVC (net8.0)** | Backend, архитектура MVC (Controllers, Views, Models) |
| **Entity Framework Core 8.0** | ORM для работы с базой данных |
| **SQLite** (`Microsoft.EntityFrameworkCore.Sqlite`) | База данных — файл `VoltageRegulators.db` |
| **ASP.NET Core Identity** | Аутентификация, хеширование паролей, роли Admin / User |
| **Bootstrap 5.3** | Адаптивная стилизация, тёмная тема |
| **Bootstrap Icons** | Иконки кнопок |
| **Chart.js** | Графики (doughnut, bar, line) |
| **SignalR** | Дашборд мониторинга и автообновление справочника на всех устройствах |
| **ClosedXML** | Экспорт данных в Excel (.xlsx) |
| **JavaScript (ES6)** | Загрузка данных через `fetch`, графики, SignalR-клиент (`wwwroot/js/`) |
| **Razor Views (.cshtml)** | Шаблоны страниц, DataAnnotations-валидация |

> Примечание: на раннем этапе использовалась MySQL (Pomelo.EntityFrameworkCore.MySql).
> В финальной версии БД — SQLite, не требующая установки сервера.
> Схема БД создаётся и обновляется через миграции EF Core (`Migrations/`).

## Требования

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)

## Настройка

Строка подключения в `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=VoltageRegulators.db"
}
```

Демо-аккаунты задаются там же, в секции `SeedData` (можно переопределить через
переменные окружения, например `SeedData__AdminPassword`, или user-secrets):

```json
"SeedData": {
  "AdminEmail": "admin@regulators.com",
  "AdminPassword": "Admin123!",
  "UserEmail": "user@regulators.com",
  "UserPassword": "User123!"
}
```

## Запуск

```bash
cd ~/Desktop/POES
dotnet run
```

Приложение доступно по адресу: **http://localhost:5199**

Порт задан в `Properties/launchSettings.json`. Он выбран вместо стандартного 5000,
потому что порт 5000 на macOS занят системным процессом ControlCenter (AirPlay Receiver).

Для доступа с других устройств локальной сети (телефон, ноутбук) запуск в сетевом режиме:

```bash
dotnet run --launch-profile VoltageRegulatorApp-LAN
```

все устройства открывают `http://<IP-этого-Mac>:5199` и работают с одной общей базой —
изменения на одном устройстве сразу видны на остальных.

База данных `VoltageRegulators.db` создаётся миграциями EF Core и наполняется
36 записями автоматически при первом запуске. Заодно создаются роли и демо-аккаунты.

Обновить схему после изменения моделей:

```bash
dotnet ef migrations add <ИмяМиграции>
dotnet ef database update
```

## Учётные записи

| Роль | Email | Пароль | Права |
|---|---|---|---|
| **Admin** | `admin@regulators.com` | `Admin123!` | Полный доступ: просмотр, добавление, редактирование, удаление |
| **User** | `user@regulators.com` | `User123!` | Только просмотр данных |

Логины/пароли можно изменить в секции `SeedData` файла `appsettings.json`
или переопределить через переменные окружения (см. раздел «Настройка»).

## Функционал

- Таблица всех стабилизаторов с сортировкой по столбцам, поиском и пагинацией — `/Regulators`
- 4 графика (Chart.js) — `/Charts`
  - Доля моделей по семействам (дырчатая диаграмма)
  - Распределение по выходному напряжению (гистограмма)
  - Средний максимальный выходной ток по семействам (столбчатая)
  - КПД в зависимости от выходного напряжения (точечная + линия)
- Фильтрация по нескольким параметрам одновременно (диапазоны Uвых, тока, падения, входа) + поиск и сортировка
- Экспорт отфильтрованного списка в **CSV** и **Excel (.xlsx)**
- Автообновление каталога, деталей и графиков через SignalR: изменения, сделанные
  с другого устройства, появляются без ручной перезагрузки страницы
- Дашборд **мониторинга в реальном времени** (SignalR) — имитация датчиков, KPI, живой график, оповещения при выходе за норму — `/Monitor`
- Добавление / редактирование / удаление записей (только Admin)
- Валидация данных (диапазоны: напряжение 1.2–24 В, ток 0.1–5 А, падение 0.2–2 В, вход 3–36 В; + проверка Uвх.min ≤ Uвх.max)
- Разграничение доступа через ASP.NET Core Identity (роли Admin и User), блокировка после 5 неудачных попыток входа

## Структура проекта

```
POES/
├── .gitignore
├── Controllers/
│   ├── HomeController.cs
│   ├── RegulatorsController.cs
│   ├── ChartsController.cs
│   ├── MonitorController.cs
│   └── AccountController.cs
├── Hubs/
│   ├── MonitoringHub.cs
│   └── RegulatorsHub.cs              (оповещения об изменениях справочника)
├── Services/
│   ├── RegulatorExporter.cs          (экспорт CSV / Excel)
│   ├── MonitoringSimulator.cs        (имитация датчиков)
│   └── MonitoringBackgroundService.cs
├── Models/
│   ├── LinearRegulator.cs
│   ├── TelemetryReading.cs
│   ├── DecimalModelBinder.cs
│   ├── ErrorViewModel.cs
│   └── ViewModels/
│       ├── RegulatorCreateViewModel.cs
│       ├── RegulatorDetailsViewModel.cs
│       ├── RegulatorIndexViewModel.cs
│       ├── RegulatorFilter.cs
│       └── RegulatorChartData.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedOptions.cs
├── Migrations/
│   └── ... (миграции EF Core: InitialCreate и последующие)
├── Views/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Home/       (Index, Privacy, Authors)
│   ├── Regulators/ (Index, Create, Edit, Delete, Details + partials)
│   ├── Charts/     (Index)
│   ├── Monitor/    (Index — дашборд реального времени)
│   ├── Account/    (Login, Register, AccessDenied)
│   └── Shared/     (_Layout, _LoginPartial, Error, _ValidationScriptsPartial, _Layout.cshtml.css)
├── wwwroot/
│   ├── css/site.css
│   ├── js/         (charts.js, monitor.js, live-updates.js, site.js)
│   ├── images/     (avatar1.jpg, avatar2.jpeg — фото авторов)
│   ├── lib/        (bootstrap 5.1.0, jquery 3.6.0, jquery-validation,
│   │                jquery-validation-unobtrusive — вендоренные библиотеки)
│   └── favicon.ico
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── seed_data.sql
├── VoltageRegulatorApp.csproj
└── README.md
```

`bin/` и `obj/` в дереве не показаны — они генерируются при сборке и исключены в `.gitignore`.

Замечание: `wwwroot/lib/` — это шаблонная вендоренная копия Bootstrap 5.1.0,
оставшаяся от Visual Studio. Приложение подключает Bootstrap 5.3.2 с CDN,
поэтому содержимое `lib/` фактически не используется (см. `Views/Shared/_Layout.cshtml`).
Файлы `Views/Home/Privacy.cshtml` и `Views/Shared/_Layout.cshtml.css` — остатки
шаблона, они не подключены ни в одном представлении. А вот `wwwroot/js/site.js`
используется — переключение тёмной/светлой темы (`_Layout.cshtml`).

## SQL-скрипт

Файл `seed_data.sql` — устаревший SQL для MySQL, приложением **не используется**
(оставлен для справки/отчёта). Схему и начальные данные (36 записей) задаёт EF Core:
`HasData` в `Data/ApplicationDbContext.cs` → миграция → БД создаётся автоматически
при запуске.