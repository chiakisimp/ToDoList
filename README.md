# Лабораторная работа №3 — ToDoList (.NET MAUI)

Android-приложение списка задач на C# и .NET MAUI. Архитектура MVVM, хранение в SQLite через Entity Framework Core.

## Возможности

- Добавление и удаление задач.
- Отметка задачи как выполненной и отмена выполнения.
- Категории: «Личное», «Работа», «Учёба», «Покупки».
- Добавление, выполнение и удаление подзадач.
- Локальное хранение данных в SQLite.
- Unit-тесты сервиса задач на xUnit.
- GitHub Actions: запуск тестов и сборка Android-приложения.

## Требования

- Visual Studio 2026 с workload **.NET MAUI** и компонентами Android.
- .NET 10 SDK.
- Android Emulator или Android-устройство с включённой отладкой по USB.

## Запуск в Visual Studio

1. Распакуйте архив.
2. Откройте `ToDoList.sln`.
3. Дождитесь восстановления NuGet-пакетов.
4. В Visual Studio откройте **Tools → Android → Android Device Manager** и создайте эмулятор (или подключите телефон).
5. Выберите `TodoList.Maui` как запускаемый проект и устройство Android.
6. Нажмите F5.

База `todolist.db3` создаётся в каталоге данных приложения на устройстве. Категории добавляются при первом создании базы.

## Запуск тестов

Из корня решения:

```bash
dotnet restore
dotnet test tests/TodoList.Tests/TodoList.Tests.csproj
```

Тесты используют SQLite in-memory и не требуют Android-эмулятора.

## Сборка Android из командной строки

Установите .NET MAUI Android workload:

```bash
dotnet workload install maui-android
dotnet restore src/TodoList.Maui/TodoList.Maui.csproj
dotnet build src/TodoList.Maui/TodoList.Maui.csproj -c Release
```

## Архитектура

- `TodoList.Core/Models` — сущности `TaskItem`, `Category`, `SubTask`.
- `TodoList.Core/Data` — EF Core `AppDbContext`.
- `TodoList.Core/Services` — интерфейс и реализация сервиса работы с данными.
- `TodoList.Core/ViewModels` — логика представления, команды и состояние экрана.
- `TodoList.Maui` — Android UI на XAML и регистрация зависимостей.
- `TodoList.Tests` — unit-тесты сервиса.
- `.github/workflows/dotnet.yml` — CI: тестирование и Android build.

## Примечание

Проект использует `EnsureCreatedAsync()` для создания локальной базы при первом запуске. Для учебной работы этого достаточно. Если в дальнейшем схема БД будет изменяться после выпуска приложения, следует перейти на EF Core Migrations.
