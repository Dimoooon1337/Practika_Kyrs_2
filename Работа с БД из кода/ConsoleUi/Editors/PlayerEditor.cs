using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы Players.
/// </summary>
public sealed class PlayerEditor : ITableEditor<Player>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Identifier("GUID игрока")
        ];
    }

    /// <inheritdoc />
    public Player ReadNew()
    {
        var entity = new Player();
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(Player entity)
    {
        entity.Username =
            Input.Text("Имя игрока", 3, 40);
        entity.RegisteredAt =
            Input.Date("Дата регистрации, UTC");
        entity.IsActive =
            Input.Boolean("Активен");
    }

    /// <inheritdoc />
    public void Print(Player entity)
    {
        Console.WriteLine(
            $"PlayerId: {entity.PlayerId}");
        Console.WriteLine(
            $"Username: {entity.Username}");
        Console.WriteLine(
            "RegisteredAt: "
            + $"{entity.RegisteredAt:yyyy-MM-ddTHH:mm:ss}");
        Console.WriteLine(
            $"IsActive: {entity.IsActive}");
        Console.WriteLine();
    }
}
