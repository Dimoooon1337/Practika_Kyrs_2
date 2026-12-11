using System.Text.Json.Serialization;

namespace HttpRequests.Models;

/// <summary>
/// Описывает общую оболочку ответа учебного REST API.
/// </summary>
/// <typeparam name="T">Тип данных ответа.</typeparam>
internal sealed class ApiResponse<T>
{
    /// <summary>
    /// Получает статус операции.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init;
    }

    /// <summary>
    /// Получает данные ответа, если они присутствуют.
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data
    {
        get;
        init;
    }
}
