using TaskManager.Repositories;
using TaskManager.Services;

// Точка входа — инициализация зависимостей и запуск UI
var repository = new TaskRepository();
var service    = new TaskService(repository);
var ui         = new ConsoleUi(service);

ui.Run();

/// <summary>
/// Консольный пользовательский интерфейс менеджера задач.
/// </summary>
/// <remarks>
/// Отвечает только за ввод/вывод. Вся бизнес-логика
/// находится в <see cref="TaskService"/>.
/// </remarks>
internal sealed class ConsoleUi
{
    private readonly TaskService _service;

    /// <summary>
    /// Инициализирует UI с указанным сервисом.
    /// </summary>
    /// <param name="service">Сервис управления задачами.</param>
    public ConsoleUi(TaskService service)
    {
        _service = service;
    }

    /// <summary>
    /// Запускает основной цикл обработки команд.
    /// </summary>
    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Менеджер задач ===");

        while (true)
        {
            ShowMenu();
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": ShowTasks("all");       break;
                    case "2": ShowTasks("active");    break;
                    case "3": ShowTasks("completed"); break;
                    case "4": AddTask();              break;
                    case "5": CompleteTask();         break;
                    case "6": DeleteTask();           break;
                    case "0":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 6.");
                        break;
                }
            }
            catch (Exception ex)
            {
                // Перехватываем все ошибки бизнес-логики и показываем
                // понятное сообщение, не прерывая работу программы.
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    private void ShowMenu()
    {
        var overdue = _service.GetOverdueCount();
        Console.WriteLine();
        Console.WriteLine("─────────────────────────────");
        Console.WriteLine("  1. Все задачи");
        Console.WriteLine("  2. Активные");
        Console.WriteLine("  3. Завершённые");
        Console.WriteLine("  4. Добавить задачу");
        Console.WriteLine("  5. Завершить задачу");
        Console.WriteLine("  6. Удалить задачу");
        Console.WriteLine("  0. Выход");
        Console.WriteLine("─────────────────────────────");
        if (overdue > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠ Просрочено: {overdue}");
            Console.ResetColor();
        }
        Console.Write("Выберите действие: ");
    }

    private void ShowTasks(string filter)
    {
        var tasks = _service.GetTasks(filter);

        if (tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        Console.WriteLine();
        foreach (var task in tasks)
        {
            if (task.IsOverdue())
                Console.ForegroundColor = ConsoleColor.Red;
            else if (task.IsCompleted)
                Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.WriteLine(task);
            Console.ResetColor();

            if (!string.IsNullOrEmpty(task.Description))
                Console.WriteLine($"     {task.Description}");
        }
    }

    private void AddTask()
    {
        Console.Write("Заголовок: ");
        var title = Console.ReadLine() ?? "";

        Console.Write("Описание (Enter — пропустить): ");
        var description = Console.ReadLine();

        Console.Write("Срок выполнения ДД.ММ.ГГГГ (Enter — пропустить): ");
        var dueDate = Console.ReadLine();

        var task = _service.CreateTask(title, description, dueDate);
        Console.WriteLine($"✓ Задача добавлена: [{task.Id}] {task.Title}");
    }

    private void CompleteTask()
    {
        Console.Write("Номер задачи для завершения: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Ошибка: введите целое число.");
            return;
        }

        _service.CompleteTask(id);
        Console.WriteLine("✓ Задача завершена.");
    }

    private void DeleteTask()
    {
        Console.Write("Номер задачи для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Ошибка: введите целое число.");
            return;
        }

        Console.Write("Подтвердите удаление (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        _service.DeleteTask(id);
        Console.WriteLine("✓ Задача удалена.");
    }
}
