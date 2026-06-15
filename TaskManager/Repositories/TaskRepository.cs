using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Repositories;

/// <summary>
/// Реализует хранилище задач на основе JSON-файла.
/// </summary>
/// <remarks>
/// Данные сохраняются в файл <c>tasks.json</c> в текущей рабочей директории.
/// При каждом изменении (добавление, завершение, удаление) файл
/// перезаписывается автоматически.
/// <para>
/// При отсутствии файла хранилище начинает работу с пустым списком —
/// сообщение об ошибке не выводится.
/// </para>
/// </remarks>
/// <seealso cref="ITaskRepository"/>
public class TaskRepository : ITaskRepository
{
    private readonly string _filePath;
    private readonly List<TaskItem> _tasks;
    private int _nextId;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TaskRepository"/>
    /// и загружает задачи из файла, если он существует.
    /// </summary>
    /// <param name="filePath">
    /// Путь к файлу хранилища. По умолчанию — <c>tasks.json</c>
    /// в текущей рабочей директории.
    /// </param>
    public TaskRepository(string filePath = "tasks.json")
    {
        _filePath = filePath;
        _tasks = LoadFromFile();
        _nextId = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
    }

    /// <inheritdoc/>
    public IReadOnlyList<TaskItem> GetAll() => _tasks.AsReadOnly();

    /// <inheritdoc/>
    public IReadOnlyList<TaskItem> GetActive() =>
        _tasks.Where(t => !t.IsCompleted).ToList().AsReadOnly();

    /// <inheritdoc/>
    public IReadOnlyList<TaskItem> GetCompleted() =>
        _tasks.Where(t => t.IsCompleted).ToList().AsReadOnly();

    /// <inheritdoc/>
    public TaskItem? FindById(int id) =>
        _tasks.FirstOrDefault(t => t.Id == id);

    /// <inheritdoc/>
    public TaskItem Add(string title, string? description = null, DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Заголовок задачи не может быть пустым.", nameof(title));

        if (title.Length > 200)
            throw new ArgumentException(
                "Заголовок задачи не должен превышать 200 символов.", nameof(title));

        var task = new TaskItem
        {
            Id          = _nextId++,
            Title       = title.Trim(),
            Description = description?.Trim(),
            DueDate     = dueDate,
            CreatedAt   = DateTime.Now
        };

        _tasks.Add(task);
        SaveToFile();

        return task;
    }

    /// <inheritdoc/>
    public void Complete(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
                "Идентификатор должен быть положительным числом.");

        var task = FindById(id)
            ?? throw new InvalidOperationException(
                $"Задача с идентификатором {id} не найдена.");

        task.IsCompleted = true;
        SaveToFile();
    }

    /// <inheritdoc/>
    public void Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
                "Идентификатор должен быть положительным числом.");

        var task = FindById(id)
            ?? throw new InvalidOperationException(
                $"Задача с идентификатором {id} не найдена.");

        _tasks.Remove(task);
        SaveToFile();
    }

    /// <summary>
    /// Загружает список задач из JSON-файла.
    /// </summary>
    /// <returns>
    /// Список задач из файла или пустой список,
    /// если файл не существует или повреждён.
    /// </returns>
    private List<TaskItem> LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return [];

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? [];
        }
        catch (JsonException)
        {
            // Файл повреждён — начинаем с пустого списка.
            // В продакшен-коде здесь стоило бы логировать ошибку.
            return [];
        }
    }

    /// <summary>
    /// Сохраняет текущий список задач в JSON-файл.
    /// </summary>
    private void SaveToFile()
    {
        var json = JsonSerializer.Serialize(_tasks, JsonOptions);
        File.WriteAllText(_filePath, json);
    }
}
