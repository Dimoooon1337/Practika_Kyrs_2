using System.Globalization;
using HttpRequests.Models;

namespace HttpRequests.Presentation;

/// <summary>
/// Выводит результаты HTTP-запросов в консоль.
/// </summary>
internal sealed class ConsoleReportWriter
{
    /// <summary>
    /// Печатает дату и курсы валют.
    /// </summary>
    /// <param name="requestedDate">Запрошенная дата.</param>
    /// <param name="table">Полученная таблица курсов.</param>
    public void WriteRates(
        DateOnly requestedDate,
        ExchangeRateTable table)
    {
        Console.WriteLine(
            $"Запрошенная дата: {requestedDate:dd.MM.yyyy}");
        Console.WriteLine(
            $"Дата курсов ЦБ: {table.EffectiveDate:dd.MM.yyyy}");
        CultureInfo culture =
            CultureInfo.GetCultureInfo("ru-RU");

        foreach (ExchangeRate rate in table.Rates)
        {
            string value = rate.RublesPerNominal.ToString(
                "F4",
                culture);
            Console.WriteLine(
                $"{rate.CurrencyCode}: {rate.Nominal} " +
                $"{rate.Name} = {value} руб.");
        }
    }

    /// <summary>
    /// Печатает подтверждение создания сотрудника.
    /// </summary>
    /// <param name="employee">Данные из ответа POST.</param>
    public void WriteCreatedEmployee(CreatedEmployee employee)
    {
        Console.WriteLine(
            $"Создан сотрудник: ID={employee.Id}, " +
            $"{employee.Name}, возраст {employee.Age}, " +
            $"зарплата {employee.Salary}.");
    }

    /// <summary>
    /// Печатает список сотрудников из ответа GET.
    /// </summary>
    /// <param name="employees">Полученные сотрудники.</param>
    public void WriteEmployees(
        IReadOnlyList<Employee> employees)
    {
        Console.WriteLine(
            $"Получено записей: {employees.Count}");

        foreach (Employee employee in employees)
        {
            Console.WriteLine(
                $"{employee.Id}: {employee.Name}, " +
                $"возраст {employee.Age}, " +
                $"зарплата {employee.Salary}.");
        }
    }
}
