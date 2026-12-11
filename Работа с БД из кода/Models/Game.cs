namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы Games.
/// </summary>
public sealed class Game : IEntity
{
    /// <summary>Идентификатор игры.</summary>
    public int GameId
    {
        get;
        set;
    }

    /// <summary>Идентификатор разработчика.</summary>
    public int DeveloperId
    {
        get;
        set;
    }

    /// <summary>Название игры.</summary>
    public string Title
    {
        get;
        set;
    } = string.Empty;

    /// <summary>Цена игры в рублях.</summary>
    public decimal Price
    {
        get;
        set;
    }

    /// <summary>Дата выхода игры.</summary>
    public DateTime ReleasedAt
    {
        get;
        set;
    }

    /// <summary>Доступна ли игра для покупки.</summary>
    public bool IsAvailable
    {
        get;
        set;
    }

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [GameId];
    }
}
