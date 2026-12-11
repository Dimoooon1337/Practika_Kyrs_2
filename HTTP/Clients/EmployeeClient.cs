using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HttpRequests.Models;

namespace HttpRequests.Clients;

/// <summary>
/// Создаёт и получает сотрудников в учебном REST API.
/// </summary>
internal sealed class EmployeeClient
{
    /// <summary>
    /// Хранит HTTP-клиент учебного REST API.
    /// </summary>
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент API сотрудников.
    /// </summary>
    /// <param name="httpClient">Настроенный HTTP-клиент.</param>
    public EmployeeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Отправляет JSON для создания сотрудника.
    /// </summary>
    /// <param name="employee">Данные нового сотрудника.</param>
    /// <returns>Созданный сотрудник с идентификатором.</returns>
    public async Task<CreatedEmployee> CreateAsync(
        CreateEmployeeRequest employee)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "create")
        {
            Content = JsonContent.Create(employee)
        };
        request.Headers.Accept.ParseAdd("application/json");
        using HttpResponseMessage response =
            await _httpClient.SendAsync(request);

        return await ReadDataAsync<CreatedEmployee>(response);
    }

    /// <summary>
    /// Получает список сотрудников.
    /// </summary>
    /// <returns>Список сотрудников из ответа API.</returns>
    public async Task<List<Employee>> GetAllAsync()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "employees");
        request.Headers.Accept.ParseAdd("application/json");
        using HttpResponseMessage response =
            await _httpClient.SendAsync(request);

        return await ReadDataAsync<List<Employee>>(response);
    }

    /// <summary>
    /// Проверяет HTTP-ответ и читает JSON-оболочку API.
    /// </summary>
    /// <typeparam name="T">Тип ожидаемых данных.</typeparam>
    /// <param name="response">Ответ HTTP-сервера.</param>
    /// <returns>Данные успешной операции.</returns>
    private static async Task<T> ReadDataAsync<T>(
        HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        string? mediaType =
            response.Content.Headers.ContentType?.MediaType;

        if (!string.Equals(
                mediaType,
                "application/json",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                "Учебный API вернул " +
                $"{mediaType ?? "неизвестный тип"} " +
                "вместо JSON. " +
                "Проверьте доступность сервиса. " +
                "Адрес ответа: " +
                $"{response.RequestMessage?.RequestUri}" +
                ".");
        }

        var options = new JsonSerializerOptions
        {
            NumberHandling =
                JsonNumberHandling.AllowReadingFromString
        };
        ApiResponse<T>? result = await response.Content
            .ReadFromJsonAsync<ApiResponse<T>>(options);

        if ((result is null) ||
            (result.Status != "success") ||
            (result.Data is null))
        {
            throw new InvalidDataException(
                "API не подтвердил успешную операцию " +
                "или не вернул данные.");
        }

        return result.Data;
    }
}
