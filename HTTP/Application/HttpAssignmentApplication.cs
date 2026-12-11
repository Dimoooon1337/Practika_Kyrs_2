using System.Text.Json;
using System.Xml;
using HttpRequests.Clients;
using HttpRequests.Models;
using HttpRequests.Presentation;

namespace HttpRequests.Application;

/// <summary>
/// Выполняет учебные сценарии запросов к двум API.
/// </summary>
internal sealed class HttpAssignmentApplication
{
    /// <summary>
    /// Хранит клиент курсов валют.
    /// </summary>
    private readonly CbrClient _cbrClient;

    /// <summary>
    /// Хранит клиент сотрудников.
    /// </summary>
    private readonly EmployeeClient _employeeClient;

    /// <summary>
    /// Хранит средство вывода результатов.
    /// </summary>
    private readonly ConsoleReportWriter _writer;

    /// <summary>
    /// Создаёт исполнитель учебных сценариев.
    /// </summary>
    /// <param name="cbrClient">Клиент API ЦБ.</param>
    /// <param name="employeeClient">Клиент сотрудников.</param>
    /// <param name="writer">Средство вывода результатов.</param>
    public HttpAssignmentApplication(
        CbrClient cbrClient,
        EmployeeClient employeeClient,
        ConsoleReportWriter writer)
    {
        _cbrClient = cbrClient;
        _employeeClient = employeeClient;
        _writer = writer;
    }

    /// <summary>
    /// Выполняет выбранные запросы и учитывает ошибки каждого.
    /// </summary>
    /// <param name="mode">Режим all, cbr или employees.</param>
    /// <param name="date">Запрошенная дата курсов.</param>
    /// <returns>Ноль при успехе всех запросов.</returns>
    public async Task<int> RunAsync(
        string mode,
        DateOnly date)
    {
        var success = true;

        if ((mode == "all") || (mode == "cbr"))
        {
            success &= await RunOperationAsync(
                "GET: курсы валют ЦБ",
                async () =>
                {
                    ExchangeRateTable table =
                        await _cbrClient.GetRatesAsync(date);
                    _writer.WriteRates(date, table);
                });
        }

        if ((mode == "all") || (mode == "employees"))
        {
            CreateEmployeeRequest[] employees =
            [
                new CreateEmployeeRequest
                {
                    Name = "Ivan Petrov",
                    Salary = 65000,
                    Age = 25
                },
                new CreateEmployeeRequest
                {
                    Name = "Anna Sidorova",
                    Salary = 72000,
                    Age = 28
                }
            ];

            foreach (CreateEmployeeRequest employee in employees)
            {
                success &= await RunOperationAsync(
                    $"POST: создание {employee.Name}",
                    async () =>
                    {
                        CreatedEmployee createdEmployee =
                            await _employeeClient.CreateAsync(
                                employee);
                        _writer.WriteCreatedEmployee(
                            createdEmployee);
                    });
            }

            success &= await RunOperationAsync(
                "GET: список сотрудников",
                async () =>
                {
                    List<Employee> result =
                        await _employeeClient.GetAllAsync();
                    _writer.WriteEmployees(result);
                });
        }

        return success ? 0 : 1;
    }

    /// <summary>
    /// Сообщает об ошибке отдельного запроса.
    /// </summary>
    /// <param name="name">Название операции.</param>
    /// <param name="operation">Выполняемая операция.</param>
    /// <returns>Признак успешного завершения.</returns>
    private static async Task<bool> RunOperationAsync(
        string name,
        Func<Task> operation)
    {
        Console.WriteLine();
        Console.WriteLine(name);

        try
        {
            await operation();
            return true;
        }
        catch (Exception exception) when (
            (exception is HttpRequestException) ||
            (exception is TaskCanceledException) ||
            (exception is InvalidDataException) ||
            (exception is JsonException) ||
            (exception is XmlException) ||
            (exception is FormatException))
        {
            Console.Error.WriteLine(
                $"Запрос не выполнен: {exception.Message}");
            return false;
        }
    }
}
