# Комфорт — подсистема «Продукция» (C#, WPF, .NET 8, Microsoft SQL Server)

Требуется Windows, .NET 8 SDK и SQL Server (LocalDB, Express или полноценный).

## 1. База данных
Ничего запускать вручную не нужно: при старте приложение само подключается к SQL Server
(сначала к серверу из `appsettings.json`, затем пробует `(localdb)\MSSQLLocalDB`, `localhost`, `.\SQLEXPRESS`),
создаёт базу `Komfort`, если её нет, и загружает таблицы и данные (20 изделий, 12 цехов, 130 связей).
Для работы нужен любой SQL Server: LocalDB ставится вместе с Visual Studio
(Visual Studio Installer → Изменить → «Хранилище и обработка данных»).

Для ручного создания базы (например, для проверки в SSMS) есть `database/komfort_mssql.sql`.
ER-диаграмма: `docs/er_diagram.pdf`. Из СУБД: SSMS → Databases → Komfort → Database Diagrams → New Diagram → печать в PDF.

## 2. Приложение
Откройте `Komfort.sln` в Visual Studio 2022 (не отдельный .csproj!) и нажмите F5.
Строка подключения — в `Komfort.App/appsettings.json` (по умолчанию LocalDB, Windows-аутентификация).
Для другого сервера замените `Server=...` (и логин/пароль, если нужна SQL-аутентификация).

    dotnet run --project Komfort.App
    dotnet test Komfort.Tests
    dotnet publish Komfort.App -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish

В папке `publish` будут `Komfort.exe` и `appsettings.json`.

## Структура
- `Komfort.App` — WPF-приложение: список продукции, форма добавления/редактирования, список цехов
- `Komfort.RawMaterial` — метод расчёта сырья (отдельная библиотека для отдельного репозитория)
- `Komfort.Tests` — xUnit-тесты
- `database/komfort_mssql.sql` — полный скрипт БД для SSMS; `database/komfort_tables.sql` — таблицы и данные, встроенные в приложение; `database/generate_mssql_script.py` — подготовка данных и генерация скрипта
- `import_data` — исходные файлы заказчика
