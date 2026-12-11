namespace HttpRequests.Models;

/// <summary>
/// Хранит дату действия и список курсов из ответа ЦБ.
/// </summary>
internal sealed class ExchangeRateTable
{
    /// <summary>
    /// Получает фактическую дату курсов из XML.
    /// </summary>
    public required DateOnly EffectiveDate
    {
        get;
        init;
    }

    /// <summary>
    /// Получает курсы валют.
    /// </summary>
    public required IReadOnlyList<ExchangeRate> Rates
    {
        get;
        init;
    }
}
