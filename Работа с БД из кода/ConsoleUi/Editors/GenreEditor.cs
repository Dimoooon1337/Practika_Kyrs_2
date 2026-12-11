using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы Genres.
/// </summary>
public sealed class GenreEditor : ITableEditor<Genre>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Integer("ID жанра")
        ];
    }

    /// <inheritdoc />
    public Genre ReadNew()
    {
        var entity = new Genre();
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(Genre entity)
    {
        entity.Name =
            Input.Text("Название", 1, 50);
    }

    /// <inheritdoc />
    public void Print(Genre entity)
    {
        Console.WriteLine(
            $"GenreId: {entity.GenreId}");
        Console.WriteLine(
            $"Name: {entity.Name}");
        Console.WriteLine();
    }
}
