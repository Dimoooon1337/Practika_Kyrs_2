namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы Players.
/// </summary>
public sealed class Player : IEntity
{
    /// <summary>Идентификатор игрока.</summary>
    public Guid PlayerId
    {
        get;
        set;
    }

    /// <summary>Уникальное имя игрока.</summary>
    public string Username
    {
        get;
        set;
    } = string.Empty;

    /// <summary>Время регистрации в UTC.</summary>
    public DateTime RegisteredAt
    {
        get;
        set;
    }

    /// <summary>Активна ли учётная запись.</summary>
    public bool IsActive
    {
        get;
        set;
    }

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [PlayerId];
    }
}
