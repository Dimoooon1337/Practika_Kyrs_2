using System.Text.Json.Serialization;

namespace HttpRequests.Models;

/// <summary>
/// Описывает сотрудника из GET /employees.
/// </summary>
internal sealed class Employee
{
    /// <summary>
    /// Получает идентификатор сотрудника.
    /// </summary>
    [JsonPropertyName("id")]
    public required int Id
    {
        get;
        init;
    }

    /// <summary>
    /// Получает имя сотрудника.
    /// </summary>
    [JsonPropertyName("employee_name")]
    public required string Name
    {
        get;
        init;
    }

    /// <summary>
    /// Получает зарплату сотрудника.
    /// </summary>
    [JsonPropertyName("employee_salary")]
    public required decimal Salary
    {
        get;
        init;
    }

    /// <summary>
    /// Получает возраст сотрудника.
    /// </summary>
    [JsonPropertyName("employee_age")]
    public required int Age
    {
        get;
        init;
    }
}
