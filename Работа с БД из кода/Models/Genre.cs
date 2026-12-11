namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы Genres.
/// </summary>
public sealed class Genre : IEntity
{
    /// <summary>Идентификатор жанра.</summary>
    public int GenreId
    {
        get;
        set;
    }

    /// <summary>Название жанра.</summary>
    public string Name
    {
        get;
        set;
    } = string.Empty;

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [GenreId];
    }
}
