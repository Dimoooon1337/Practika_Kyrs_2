using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы GameGenres.
/// </summary>
public sealed class GameGenreEditor : ITableEditor<GameGenre>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Integer("ID игры"),
            Input.Integer("ID жанра")
        ];
    }

    /// <inheritdoc />
    public GameGenre ReadNew()
    {
        var entity = new GameGenre();
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(GameGenre entity)
    {
        entity.GameId =
            Input.Integer("ID игры");
        entity.GenreId =
            Input.Integer("ID жанра");
    }

    /// <inheritdoc />
    public void Print(GameGenre entity)
    {
        Console.WriteLine(
            $"GameId: {entity.GameId}");
        Console.WriteLine(
            $"GenreId: {entity.GenreId}");
        Console.WriteLine();
    }
}
