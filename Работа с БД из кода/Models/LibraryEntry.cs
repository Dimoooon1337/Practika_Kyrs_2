namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы LibraryEntries.
/// </summary>
public sealed class LibraryEntry : IEntity
{
    /// <summary>Идентификатор игрока.</summary>
    public Guid PlayerId
    {
        get;
        set;
    }

    /// <summary>Идентификатор игры.</summary>
    public int GameId
    {
        get;
        set;
    }

    /// <summary>Время покупки в UTC.</summary>
    public DateTime PurchasedAt
    {
        get;
        set;
    }

    /// <summary>Цена покупки в рублях.</summary>
    public decimal PurchasePrice
    {
        get;
        set;
    }

    /// <summary>Количество часов в игре.</summary>
    public decimal PlayTimeHours
    {
        get;
        set;
    }

    /// <summary>Пройдена ли игра.</summary>
    public bool IsCompleted
    {
        get;
        set;
    }

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [PlayerId, GameId];
    }
}
