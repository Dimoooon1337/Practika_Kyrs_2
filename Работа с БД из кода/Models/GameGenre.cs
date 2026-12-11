namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы GameGenres.
/// </summary>
public sealed class GameGenre : IEntity
{
    /// <summary>Идентификатор игры.</summary>
    public int GameId
    {
        get;
        set;
    }

    /// <summary>Идентификатор жанра.</summary>
    public int GenreId
    {
        get;
        set;
    }

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [GameId, GenreId];
    }
}
