using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Отвечает за ввод и отображение одной сущности.
/// </summary>
/// <typeparam name="TEntity">Тип записи.</typeparam>
public interface ITableEditor<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>Читает первичный ключ.</summary>
    /// <returns>Значения ключа.</returns>
    object[] ReadKey();

    /// <summary>Читает новую запись.</summary>
    /// <returns>Заполненная запись.</returns>
    TEntity ReadNew();

    /// <summary>
    /// Читает новые значения существующей записи.
    /// </summary>
    /// <param name="entity">Редактируемая запись.</param>
    void Edit(TEntity entity);

    /// <summary>Выводит все поля записи.</summary>
    /// <param name="entity">Отображаемая запись.</param>
    void Print(TEntity entity);
}
