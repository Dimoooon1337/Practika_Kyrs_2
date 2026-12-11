using System.Globalization;
using HttpRequests.Models;
using HttpRequests.Parsing;

namespace HttpRequests.Clients;

/// <summary>
/// Получает курсы валют через HTTP API Банка России.
/// </summary>
internal sealed class CbrClient
{
    /// <summary>
    /// Хранит HTTP-клиент для запросов к ЦБ.
    /// </summary>
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент API ЦБ.
    /// </summary>
    /// <param name="httpClient">Настроенный HTTP-клиент.</param>
    public CbrClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Запрашивает курсы на указанную дату.
    /// </summary>
    /// <param name="date">Дата запроса курсов.</param>
    /// <returns>Таблица курсов из XML-ответа.</returns>
    public async Task<ExchangeRateTable> GetRatesAsync(
        DateOnly date)
    {
        string formattedDate = date.ToString(
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture);
        string path = "scripts/XML_daily.asp?date_req=" +
            formattedDate;
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            path);
        request.Headers.Accept.ParseAdd("application/xml");

        using HttpResponseMessage response =
            await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        using Stream stream =
            await response.Content.ReadAsStreamAsync();

        return ExchangeRateXmlParser.Parse(stream);
    }
}
