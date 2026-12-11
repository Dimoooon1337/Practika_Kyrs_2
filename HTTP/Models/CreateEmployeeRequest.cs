using System.Text.Json.Serialization;

namespace HttpRequests.Models;

/// <summary>
/// Описывает JSON для создания сотрудника в учебном API.
/// </summary>
internal sealed class CreateEmployeeRequest
{
    /// <summary>
    /// Получает имя сотрудника.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init;
    }

    /// <summary>
    /// Получает зарплату сотрудника.
    /// </summary>
    [JsonPropertyName("salary")]
    public required decimal Salary
    {
        get;
        init;
    }

    /// <summary>
    /// Получает возраст сотрудника.
    /// </summary>
    [JsonPropertyName("age")]
    public required int Age
    {
        get;
        init;
    }
}
