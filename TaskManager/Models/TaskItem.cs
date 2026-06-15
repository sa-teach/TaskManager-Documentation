namespace TaskManager.Models;

/// <summary>
/// Представляет одну задачу пользователя.
/// </summary>
/// <remarks>
/// Используется как модель данных при сохранении в JSON.
/// Все свойства допускают сериализацию через <c>System.Text.Json</c>
/// без дополнительных атрибутов.
/// </remarks>
public class TaskItem
{
    /// <summary>
    /// Получает или задаёт уникальный идентификатор задачи.
    /// </summary>
    /// <value>
    /// Целое число, автоматически присваиваемое при создании.
    /// Начинается с 1 и увеличивается на 1 для каждой новой задачи.
    /// </value>
    public int Id { get; set; }

    /// <summary>
    /// Получает или задаёт заголовок задачи.
    /// </summary>
    /// <value>Непустая строка длиной не более 200 символов.</value>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задаёт описание задачи.
    /// </summary>
    /// <value>
    /// Строка длиной не более 2 000 символов
    /// или <see langword="null"/>, если описание не задано.
    /// </value>
    public string? Description { get; set; }

    /// <summary>
    /// Получает или задаёт признак завершённости задачи.
    /// </summary>
    /// <value>
    /// <see langword="true"/> — задача завершена;
    /// <see langword="false"/> — задача активна (значение по умолчанию).
    /// </value>
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Получает или задаёт дату и время создания задачи.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Получает или задаёт срок выполнения задачи.
    /// </summary>
    /// <value>
    /// Дата срока выполнения или <see langword="null"/>,
    /// если срок не установлен.
    /// </value>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Возвращает заголовок задачи, усечённый до указанной длины.
    /// Если заголовок был усечён, добавляется «...».
    /// </summary>
    /// <param name="maxLength">
    /// Максимальная длина результирующей строки, включая «...».
    /// Должен быть не менее 4.
    /// </param>
    /// <returns>
    /// Усечённый заголовок или полный заголовок, если он короче
    /// <paramref name="maxLength"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если <paramref name="maxLength"/> меньше 4.
    /// </exception>
    /// <example>
    /// <code>
    /// var task = new TaskItem { Title = "Подготовить отчёт за квартал" };
    /// string short = task.GetTruncatedTitle(15);
    /// // short == "Подготовить ..."
    /// </code>
    /// </example>
    public string GetTruncatedTitle(int maxLength)
    {
        if (maxLength < 4)
            throw new ArgumentOutOfRangeException(nameof(maxLength),
                "Максимальная длина должна быть не менее 4.");

        if (Title.Length <= maxLength)
            return Title;

        return Title[..(maxLength - 3)] + "...";
    }

    /// <summary>
    /// Определяет, является ли задача просроченной.
    /// </summary>
    /// <returns>
    /// <see langword="true"/>, если срок выполнения задан,
    /// задача не завершена и срок уже прошёл; иначе <see langword="false"/>.
    /// </returns>
    public bool IsOverdue()
    {
        return DueDate.HasValue && !IsCompleted && DueDate.Value < DateTime.Now;
    }

    // -------------------------------------------------------------------------
    // ПРИМЕР ПЛОХОГО КОММЕНТАРИЯ — намеренно оставлен для демонстрации:
    // Комментарий ниже бесполезен — он просто повторяет название метода.
    // Такие комментарии не несут информации и засоряют код.
    // -------------------------------------------------------------------------

    public override string ToString()
    {
        var status = IsCompleted ? "✓" : "○";
        var due = DueDate.HasValue ? $" | до {DueDate.Value:dd.MM.yyyy}" : "";
        return $"[{status}] {Id}. {Title}{due}";
    }
}
