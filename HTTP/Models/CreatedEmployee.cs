using System.Text.Json.Serialization;

namespace HttpRequests.Models;

/// <summary>
/// Описывает данные сотрудника в ответе на POST-запрос.
/// </summary>
internal sealed class CreatedEmployee
{
    /// <summary>
    /// Получает выданный API идентификатор.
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
