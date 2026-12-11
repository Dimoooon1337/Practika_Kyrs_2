using Practice.GameLibrary.Data;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Управляет выбором технологии и таблицы.
/// </summary>
public sealed class ConsoleApplication
{
    /// <summary>Фабрика меню таблиц.</summary>
    private readonly TableMenuFactory _menuFactory;

    /// <summary>Создаёт консольное приложение.</summary>
    /// <param name="menuFactory">Фабрика меню.</param>
    public ConsoleApplication(TableMenuFactory menuFactory)
    {
        _menuFactory = menuFactory;
    }

    /// <summary>Запускает основное меню.</summary>
    /// <returns>Задача работы приложения.</returns>
    public async Task RunAsync()
    {
        Console.WriteLine("Библиотека видеоигр: CRUD");

        while (true)
        {
            Console.WriteLine(
                "\n1 - ADO.NET; 2 - Entity Framework Core; "
                + "0 - Выход");
            int choice = Input.Integer("Технология", 0, 2);

            if (choice == 0)
            {
                return;
            }

            var mode = (DataAccessMode)choice;
            await SelectTableAsync(_menuFactory.Create(mode));
        }
    }

    /// <summary>
    /// Показывает таблицы и запускает выбранное меню.
    /// </summary>
    /// <param name="menus">Доступные таблицы.</param>
    /// <returns>Задача выбора таблиц.</returns>
    private static async Task SelectTableAsync(
        IReadOnlyList<ITableMenu> menus)
    {
        while (true)
        {
            for (var index = 0; index < menus.Count; index++)
            {
                Console.WriteLine(
                    $"{index + 1} - {menus[index].Title}");
            }

            Console.WriteLine("0 - К выбору технологии");
            int choice =
                Input.Integer("Таблица", 0, menus.Count);

            if (choice == 0)
            {
                return;
            }

            await menus[choice - 1].RunAsync();
        }
    }
}
