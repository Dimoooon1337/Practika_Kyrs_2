namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Предоставляет меню операций над одной таблицей.
/// </summary>
public interface ITableMenu
{
    /// <summary>Название таблицы для пользователя.</summary>
    string Title
    {
        get;
    }

    /// <summary>
    /// Запускает цикл CRUD до возврата в список.
    /// </summary>
    /// <returns>Задача выполнения меню.</returns>
    Task RunAsync();
}
