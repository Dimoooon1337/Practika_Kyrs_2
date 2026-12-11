namespace Practice.GameLibrary.Models;

/// <summary>
/// Предоставляет значения первичного ключа записи.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Возвращает ключ в порядке столбцов в БД.
    /// </summary>
    /// <returns>
    /// Значения простого или составного ключа.
    /// </returns>
    object[] GetKey();
}
