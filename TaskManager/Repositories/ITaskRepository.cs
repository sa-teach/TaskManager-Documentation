using TaskManager.Models;

namespace TaskManager.Repositories;

/// <summary>
/// Определяет контракт для хранилища задач.
/// </summary>
/// <remarks>
/// Интерфейс позволяет подменять реализацию хранилища
/// (например, заменить файловое хранилище на базу данных)
/// без изменения бизнес-логики.
/// <para>
/// Используется в связке с <see cref="TaskRepository"/>
/// как конкретная реализация на основе JSON-файла.
/// </para>
/// </remarks>
public interface ITaskRepository
{
    /// <summary>
    /// Возвращает все задачи из хранилища.
    /// </summary>
    /// <returns>
    /// Список всех задач. Если задач нет, возвращает пустой список.
    /// </returns>
    IReadOnlyList<TaskItem> GetAll();

    /// <summary>
    /// Возвращает только активные (незавершённые) задачи.
    /// </summary>
    /// <returns>Список активных задач или пустой список.</returns>
    IReadOnlyList<TaskItem> GetActive();

    /// <summary>
    /// Возвращает только завершённые задачи.
    /// </summary>
    /// <returns>Список завершённых задач или пустой список.</returns>
    IReadOnlyList<TaskItem> GetCompleted();

    /// <summary>
    /// Ищет задачу по идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор задачи.</param>
    /// <returns>
    /// Найденная задача или <see langword="null"/>,
    /// если задача с указанным идентификатором не существует.
    /// </returns>
    TaskItem? FindById(int id);

    /// <summary>
    /// Добавляет новую задачу в хранилище.
    /// </summary>
    /// <param name="title">
    /// Заголовок задачи. Не может быть <see langword="null"/>
    /// или пустой строкой. Максимальная длина — 200 символов.
    /// </param>
    /// <param name="description">
    /// Описание задачи. Необязательный параметр.
    /// Максимальная длина — 2 000 символов.
    /// </param>
    /// <param name="dueDate">
    /// Срок выполнения. Если <see langword="null"/> — срок не установлен.
    /// </param>
    /// <returns>Добавленная задача с присвоенным идентификатором.</returns>
    /// <exception cref="ArgumentException">
    /// Выбрасывается, если <paramref name="title"/> пуст или превышает
    /// допустимую длину.
    /// </exception>
    TaskItem Add(string title, string? description = null, DateTime? dueDate = null);

    /// <summary>
    /// Помечает задачу как завершённую.
    /// </summary>
    /// <param name="id">Идентификатор задачи для завершения.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если <paramref name="id"/> меньше или равен нулю.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если задача с указанным идентификатором не найдена.
    /// </exception>
    void Complete(int id);

    /// <summary>
    /// Удаляет задачу из хранилища.
    /// </summary>
    /// <param name="id">Идентификатор задачи для удаления.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если <paramref name="id"/> меньше или равен нулю.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, если задача с указанным идентификатором не найдена.
    /// </exception>
    void Delete(int id);
}
