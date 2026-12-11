using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы LibraryEntries.
/// </summary>
public sealed class LibraryEntryEditor :
    ITableEditor<LibraryEntry>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Identifier("GUID игрока"),
            Input.Integer("ID игры")
        ];
    }

    /// <inheritdoc />
    public LibraryEntry ReadNew()
    {
        var entity = new LibraryEntry();
        entity.PlayerId =
            Input.Identifier("GUID игрока");
        entity.GameId =
            Input.Integer("ID игры");
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(LibraryEntry entity)
    {
        entity.PurchasedAt =
            Input.Date("Дата покупки, UTC");
        entity.PurchasePrice =
            Input.Amount("Цена покупки, руб.");
        entity.PlayTimeHours =
            Input.Amount("Часы в игре");
        entity.IsCompleted =
            Input.Boolean("Игра пройдена");
    }

    /// <inheritdoc />
    public void Print(LibraryEntry entity)
    {
        Console.WriteLine(
            $"PlayerId: {entity.PlayerId}");
        Console.WriteLine(
            $"GameId: {entity.GameId}");
        Console.WriteLine(
            "PurchasedAt: "
            + $"{entity.PurchasedAt:yyyy-MM-ddTHH:mm:ss}");
        Console.WriteLine(
            $"PurchasePrice: {entity.PurchasePrice:0.00}");
        Console.WriteLine(
            $"PlayTimeHours: {entity.PlayTimeHours:0.00}");
        Console.WriteLine(
            $"IsCompleted: {entity.IsCompleted}");
        Console.WriteLine();
    }
}
