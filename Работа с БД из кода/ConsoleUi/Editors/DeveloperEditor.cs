using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi.Editors;

/// <summary>
/// Читает и выводит данные таблицы Developers.
/// </summary>
public sealed class DeveloperEditor : ITableEditor<Developer>
{
    /// <inheritdoc />
    public object[] ReadKey()
    {
        return
        [
            Input.Integer("ID разработчика")
        ];
    }

    /// <inheritdoc />
    public Developer ReadNew()
    {
        var entity = new Developer();
        Edit(entity);

        return entity;
    }

    /// <inheritdoc />
    public void Edit(Developer entity)
    {
        entity.Name =
            Input.Text("Название", 1, 100);
        entity.Country =
            Input.OptionalText("Страна (пусто - NULL)", 60);
    }

    /// <inheritdoc />
    public void Print(Developer entity)
    {
        Console.WriteLine(
            $"DeveloperId: {entity.DeveloperId}");
        Console.WriteLine(
            $"Name: {entity.Name}");
        Console.WriteLine(
            $"Country: {entity.Country}");
        Console.WriteLine();
    }
}
