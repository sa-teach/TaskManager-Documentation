# TaskManager — Консольный менеджер задач

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![C#](https://img.shields.io/badge/Language-C%23%2012-blue)
![License](https://img.shields.io/badge/License-MIT-green)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey)

Консольная программа для управления личным списком задач.
Поддерживает добавление, завершение и удаление задач с автоматическим
сохранением данных в JSON-файл.

## Возможности

- Добавление задачи с заголовком, описанием и сроком выполнения
- Просмотр всех задач или фильтрация по статусу (активные / завершённые)
- Завершение и удаление задач с подтверждением
- Автоматическое сохранение в файл `tasks.json`
- Выделение просроченных задач цветом в консоли

## Системные требования

- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) или SDK
- Windows 10+, Ubuntu 22.04+, macOS 12+

## Установка и запуск

### Запуск из исходного кода

```bash
git clone https://github.com/ВАШ_ЛОГИН/TaskManager
cd TaskManager
dotnet run --project TaskManager/TaskManager.csproj
```

### Сборка исполняемого файла

```bash
dotnet publish TaskManager/TaskManager.csproj -c Release -o ./publish
```

Затем запустить:

```bash
./publish/TaskManager          # Linux / macOS
publish\TaskManager.exe        # Windows
```

## Использование

После запуска отображается главное меню:

```
=== Менеджер задач ===

─────────────────────────────
  1. Все задачи
  2. Активные
  3. Завершённые
  4. Добавить задачу
  5. Завершить задачу
  6. Удалить задачу
  0. Выход
─────────────────────────────
Выберите действие:
```

Введите номер нужного действия и следуйте подсказкам.

### Пример добавления задачи

```
Выберите действие: 4
Заголовок: Сдать отчёт за квартал
Описание (Enter — пропустить):
Срок выполнения ДД.ММ.ГГГГ (Enter — пропустить): 15.07.2025
✓ Задача добавлена: [1] Сдать отчёт за квартал
```

## Структура проекта

```
TaskManager.sln
│
├── TaskManager/                      # Основной проект
│   ├── Models/
│   │   └── TaskItem.cs               # Модель задачи
│   ├── Repositories/
│   │   ├── ITaskRepository.cs        # Интерфейс хранилища
│   │   └── TaskRepository.cs         # Реализация (JSON-файл)
│   ├── Services/
│   │   └── TaskService.cs            # Бизнес-логика
│   └── Program.cs                    # Точка входа + ConsoleUi
│
└── docs/
    ├── diagrams/
    │   ├── class-diagram.drawio      # Диаграмма классов
    │   ├── sequence-add-task.drawio  # Диаграмма последовательности
    │   └── diagrams-mermaid.md       # Диаграммы в формате Mermaid
    └── ...
```

## Архитектура

Проект использует трёхслойную архитектуру:

```
ConsoleUi → TaskService → ITaskRepository ← TaskRepository → tasks.json
```

- **`ConsoleUi`** — ввод/вывод, не содержит бизнес-логики
- **`TaskService`** — валидация, бизнес-правила
- **`TaskRepository`** — работа с данными (JSON-файл)
- **`ITaskRepository`** — контракт хранилища, позволяет подменить реализацию

Подробная диаграмма классов: [docs/diagrams/class-diagram.drawio](docs/diagrams/class-diagram.drawio)

## Документация

| Документ | Описание |
|---|---|
| [Техническое задание](docs/tz.pdf) | Требования по ГОСТ 19.201-78 |
| [Руководство пользователя](docs/user-guide.pdf) | Для конечного пользователя |
| [Диаграмма классов](docs/diagrams/class-diagram.drawio) | Архитектура проекта |
| [Диаграмма последовательности](docs/diagrams/sequence-add-task.drawio) | Сценарий добавления задачи |

## Лицензия

[MIT](LICENSE)
