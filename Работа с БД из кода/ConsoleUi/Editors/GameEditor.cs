using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы Games.
/// </summary>
public sealed class GameEditor : ITableEditor<Game>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Integer("ID игры")
        ];
    }

    /// <inheritdoc />
    public Game ReadNew()
    {
        var entity = new Game();
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(Game entity)
    {
        entity.DeveloperId =
            Input.Integer("ID разработчика");
        entity.Title =
            Input.Text("Название", 1, 120);
        entity.Price =
            Input.Amount("Цена, руб.");
        entity.ReleasedAt =
            Input.Date("Дата выхода");
        entity.IsAvailable =
            Input.Boolean("Доступна для покупки");
    }

    /// <inheritdoc />
    public void Print(Game entity)
    {
        Console.WriteLine(
            $"GameId: {entity.GameId}");
        Console.WriteLine(
            $"DeveloperId: {entity.DeveloperId}");
        Console.WriteLine(
            $"Title: {entity.Title}");
        Console.WriteLine(
            $"Price: {entity.Price:0.00}");
        Console.WriteLine(
            "ReleasedAt: "
            + $"{entity.ReleasedAt:yyyy-MM-ddTHH:mm:ss}");
        Console.WriteLine(
            $"IsAvailable: {entity.IsAvailable}");
        Console.WriteLine();
    }
}
