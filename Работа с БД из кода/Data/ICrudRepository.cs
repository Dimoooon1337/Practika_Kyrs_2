using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data;

/// <summary>
/// Описывает одинаковые CRUD-операции для двух технологий.
/// </summary>
/// <typeparam name="TEntity">Тип записи таблицы.</typeparam>
public interface ICrudRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Читает все записи таблицы.
    /// </summary>
    /// <returns>Найденные записи.</returns>
    Task<IReadOnlyList<TEntity>> GetAllAsync();

    /// <summary>
    /// Ищет запись по первичному ключу.
    /// </summary>
    /// <param name="key">Значения ключа.</param>
    /// <returns>Запись или null.</returns>
    Task<TEntity?> FindAsync(object[] key);

    /// <summary>
    /// Добавляет запись и возвращает сгенерированные поля.
    /// </summary>
    /// <param name="entity">Новая запись.</param>
    /// <returns>Сохранённая запись.</returns>
    Task<TEntity> CreateAsync(TEntity entity);

    /// <summary>
    /// Изменяет существующую запись.
    /// </summary>
    /// <param name="key">Исходный ключ.</param>
    /// <param name="entity">Новые значения.</param>
    /// <returns>Найдена ли запись.</returns>
    Task<bool> UpdateAsync(object[] key, TEntity entity);

    /// <summary>
    /// Удаляет запись по ключу.
    /// </summary>
    /// <param name="key">Значения ключа.</param>
    /// <returns>Удалена ли запись.</returns>
    Task<bool> DeleteAsync(object[] key);
}
