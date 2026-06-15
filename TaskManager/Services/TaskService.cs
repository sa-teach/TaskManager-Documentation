using TaskManager.Models;
using TaskManager.Repositories;

namespace TaskManager.Services;

/// <summary>
/// Предоставляет бизнес-логику управления задачами.
/// </summary>
/// <remarks>
/// Служит посредником между пользовательским интерфейсом
/// и <see cref="ITaskRepository"/>.
/// Содержит валидацию и бизнес-правила, которые не относятся
/// к ответственности хранилища.
/// </remarks>
public class TaskService
{
    private readonly ITaskRepository _repository;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TaskService"/>.
    /// </summary>
    /// <param name="repository">
    /// Хранилище задач. Не может быть <see langword="null"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Выбрасывается, если <paramref name="repository"/>
    /// равен <see langword="null"/>.
    /// </exception>
    public TaskService(ITaskRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Создаёт новую задачу после валидации входных данных.
    /// </summary>
    /// <param name="title">Заголовок задачи (1–200 символов).</param>
    /// <param name="description">Описание задачи (необязательно).</param>
    /// <param name="dueDateInput">
    /// Срок выполнения в формате <c>дд.мм.гггг</c>.
    /// Пустая строка или <see langword="null"/> — срок не устанавливается.
    /// </param>
    /// <returns>Созданная задача.</returns>
    /// <exception cref="ArgumentException">
    /// Выбрасывается при невалидных входных данных.
    /// </exception>
    public TaskItem CreateTask(string title, string? description, string? dueDateInput)
    {
        DateTime? dueDate = null;

        if (!string.IsNullOrWhiteSpace(dueDateInput))
        {
            if (!DateTime.TryParseExact(dueDateInput, "dd.MM.yyyy",
                    null, System.Globalization.DateTimeStyles.None, out var parsed))
            {
                throw new ArgumentException(
                    "Неверный формат даты. Используйте ДД.ММ.ГГГГ.",
                    nameof(dueDateInput));
            }

            dueDate = parsed;
        }

        return _repository.Add(title, description, dueDate);
    }

    /// <summary>
    /// Возвращает список задач по заданному фильтру.
    /// </summary>
    /// <param name="filter">
    /// Фильтр отображения:
    /// <list type="bullet">
    ///   <item><description><c>all</c> — все задачи</description></item>
    ///   <item><description><c>active</c> — только активные</description></item>
    ///   <item><description><c>completed</c> — только завершённые</description></item>
    /// </list>
    /// </param>
    /// <returns>Отфильтрованный список задач.</returns>
    public IReadOnlyList<TaskItem> GetTasks(string filter = "all") =>
        filter switch
        {
            "active"    => _repository.GetActive(),
            "completed" => _repository.GetCompleted(),
            _           => _repository.GetAll()
        };

    /// <summary>
    /// Помечает задачу как завершённую.
    /// </summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <seealso cref="ITaskRepository.Complete(int)"/>
    public void CompleteTask(int id) => _repository.Complete(id);

    /// <summary>
    /// Удаляет задачу.
    /// </summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <seealso cref="ITaskRepository.Delete(int)"/>
    public void DeleteTask(int id) => _repository.Delete(id);

    /// <summary>
    /// Возвращает количество просроченных активных задач.
    /// </summary>
    /// <returns>
    /// Количество задач, у которых установлен срок выполнения,
    /// задача не завершена и срок уже прошёл.
    /// </returns>
    public int GetOverdueCount() =>
        _repository.GetActive().Count(t => t.IsOverdue());
}
