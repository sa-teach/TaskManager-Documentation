# Диаграммы проекта TaskManager (Mermaid)

Этот файл содержит диаграммы в формате Mermaid.
GitHub отрисовывает их автоматически — никаких дополнительных инструментов не нужно.
Для локального предпросмотра используй [mermaid.live](https://mermaid.live).

---

## Диаграмма классов

```mermaid
classDiagram
    class TaskItem {
        +int Id
        +string Title
        +string? Description
        +bool IsCompleted
        +DateTime CreatedAt
        +DateTime? DueDate
        +GetTruncatedTitle(maxLength int) string
        +IsOverdue() bool
        +ToString() string
    }

    class ITaskRepository {
        <<interface>>
        +GetAll() IReadOnlyList~TaskItem~
        +GetActive() IReadOnlyList~TaskItem~
        +GetCompleted() IReadOnlyList~TaskItem~
        +FindById(id int) TaskItem?
        +Add(title string, description string?, dueDate DateTime?) TaskItem
        +Complete(id int) void
        +Delete(id int) void
    }

    class TaskRepository {
        -string _filePath
        -List~TaskItem~ _tasks
        -int _nextId
        +TaskRepository(filePath string)
        +GetAll() IReadOnlyList~TaskItem~
        +GetActive() IReadOnlyList~TaskItem~
        +GetCompleted() IReadOnlyList~TaskItem~
        +FindById(id int) TaskItem?
        +Add(title string, description string?, dueDate DateTime?) TaskItem
        +Complete(id int) void
        +Delete(id int) void
        -LoadFromFile() List~TaskItem~
        -SaveToFile() void
    }

    class TaskService {
        -ITaskRepository _repository
        +TaskService(repository ITaskRepository)
        +CreateTask(title string, description string?, dueDateInput string?) TaskItem
        +GetTasks(filter string) IReadOnlyList~TaskItem~
        +CompleteTask(id int) void
        +DeleteTask(id int) void
        +GetOverdueCount() int
    }

    class ConsoleUi {
        -TaskService _service
        +ConsoleUi(service TaskService)
        +Run() void
        -ShowMenu() void
        -ShowTasks(filter string) void
        -AddTask() void
        -CompleteTask() void
        -DeleteTask() void
    }

    ITaskRepository <|.. TaskRepository : реализует
    TaskRepository o-- TaskItem : хранит
    TaskService ..> ITaskRepository : использует
    ConsoleUi --> TaskService : использует
```

---

## Диаграмма последовательности: добавление задачи

```mermaid
sequenceDiagram
    actor User as Пользователь
    participant UI as ConsoleUi
    participant SVC as TaskService
    participant REPO as TaskRepository
    participant FS as File System

    User->>UI: Ввод команды «4» (добавить)
    UI-->>User: Запрос заголовка
    User->>UI: «Сдать отчёт»
    UI-->>User: Запрос описания (Enter — пропустить)
    User->>UI: (пусто)
    UI-->>User: Запрос срока (ДД.ММ.ГГГГ)
    User->>UI: «15.07.2025»

    UI->>SVC: CreateTask("Сдать отчёт", null, "15.07.2025")
    Note over SVC: Валидация: парсинг даты
    SVC->>REPO: Add("Сдать отчёт", null, 15.07.2025)
    Note over REPO: new TaskItem { Id=1, ... }
    REPO->>FS: File.WriteAllText("tasks.json", json)
    FS-->>REPO: OK
    REPO-->>SVC: TaskItem (id=1)
    SVC-->>UI: TaskItem (id=1)
    UI-->>User: «✓ Задача добавлена: [1] Сдать отчёт»
```

---

## Диаграмма последовательности: запуск программы (загрузка данных)

```mermaid
sequenceDiagram
    participant OS as ОС
    participant P as Program.cs
    participant REPO as TaskRepository
    participant FS as File System

    OS->>P: Запуск процесса
    P->>REPO: new TaskRepository("tasks.json")
    REPO->>FS: File.Exists("tasks.json")?

    alt Файл существует
        FS-->>REPO: true
        REPO->>FS: File.ReadAllText("tasks.json")
        FS-->>REPO: JSON-строка
        Note over REPO: JsonSerializer.Deserialize()
        REPO-->>P: Загружено N задач
    else Файл не существует
        FS-->>REPO: false
        REPO-->>P: Пустой список
    end

    P->>P: new TaskService(repository)
    P->>P: new ConsoleUi(service)
    P->>P: ui.Run()
    Note over P: Основной цикл меню запущен
```

---

## Flowchart: логика команды «добавить задачу»

```mermaid
flowchart TD
    Start([Пользователь выбирает «4»]) --> InputTitle[Ввод заголовка]
    InputTitle --> ValidTitle{Заголовок пустой?}
    ValidTitle -- Да --> ErrEmpty[Ошибка: заголовок не может быть пустым]
    ErrEmpty --> InputTitle

    ValidTitle -- Нет --> LenCheck{Длина > 200?}
    LenCheck -- Да --> ErrLen[Ошибка: превышена максимальная длина]
    ErrLen --> InputTitle

    LenCheck -- Нет --> InputDesc[Ввод описания / Enter]
    InputDesc --> InputDate[Ввод срока ДД.ММ.ГГГГ / Enter]
    InputDate --> ValidDate{Дата введена?}

    ValidDate -- Нет --> CreateTask[TaskRepository.Add]
    ValidDate -- Да --> ParseDate{Формат корректен?}
    ParseDate -- Нет --> ErrDate[Ошибка: неверный формат даты]
    ErrDate --> InputDate
    ParseDate -- Да --> CreateTask

    CreateTask --> SaveFile[Сохранение в tasks.json]
    SaveFile --> ShowSuccess[«✓ Задача добавлена»]
    ShowSuccess --> End([Возврат в главное меню])
```
