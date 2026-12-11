using System.Text;
using Practice.GameLibrary.Configuration;
using Practice.GameLibrary.ConsoleUi;

namespace Practice.GameLibrary;

/// <summary>
/// Настраивает и запускает консольную утилиту.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Загружает конфигурацию и запускает меню.
    /// </summary>
    /// <returns>Код завершения процесса.</returns>
    private static async Task<int> Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            string connectionString =
                ConnectionSettings.Load(
                    AppContext.BaseDirectory);
            var factory = new TableMenuFactory(connectionString);
            var application = new ConsoleApplication(factory);
            await application.RunAsync();

            return 0;
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nВвод завершён.");

            return 0;
        }
        catch (Exception exception) when (
            exception is IOException or InvalidDataException)
        {
            Console.Error.WriteLine(
                "Не удалось прочитать appsettings.json. "
                + "Проверьте файл и "
                + "ConnectionStrings:GameLibrary.");

            return 1;
        }
        catch (ArgumentException)
        {
            Console.Error.WriteLine(
                "Некорректная строка подключения "
                + "в конфигурации.");

            return 1;
        }
    }
}
