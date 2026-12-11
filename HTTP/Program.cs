using System.Globalization;
using System.Text;
using HttpRequests.Application;
using HttpRequests.Clients;
using HttpRequests.Presentation;

namespace HttpRequests;

/// <summary>
/// Создаёт зависимости и запускает выбранное задание.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Проверяет аргументы и запускает HTTP-запросы.
    /// </summary>
    /// <param name="args">Режим и необязательная дата.</param>
    /// <returns>Ноль при успехе, иначе код ошибки.</returns>
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string mode = args.Length > 0 ? args[0] : "all";
        var date = new DateOnly(2025, 1, 14);

        if ((args.Length > 2) ||
            ((mode != "all") && (mode != "cbr") &&
             (mode != "employees")) ||
            ((mode == "employees") && (args.Length > 1)))
        {
            Console.Error.WriteLine(
                "Режимы: all [дд.ММ.гггг], " +
                "cbr [дд.ММ.гггг], employees.");
            return 2;
        }

        if ((args.Length == 2) &&
            !DateOnly.TryParseExact(
                args[1],
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
        {
            Console.Error.WriteLine(
                "Введите дату в формате дд.ММ.гггг.");
            return 2;
        }

        using var cbrHttpClient = new HttpClient
        {
            BaseAddress = new Uri("https://www.cbr.ru/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        using var employeeHttpClient = new HttpClient
        {
            BaseAddress = new Uri(
                "https://dummy.restapiexample.com/api/v1/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        var application = new HttpAssignmentApplication(
            new CbrClient(cbrHttpClient),
            new EmployeeClient(employeeHttpClient),
            new ConsoleReportWriter());

        return await application.RunAsync(mode, date);
    }
}
