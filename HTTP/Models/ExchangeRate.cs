namespace HttpRequests.Models;

/// <summary>
/// Хранит стоимость номинала иностранной валюты в рублях.
/// </summary>
internal sealed class ExchangeRate
{
    /// <summary>
    /// Получает буквенный код валюты.
    /// </summary>
    public required string CurrencyCode
    {
        get;
        init;
    }

    /// <summary>
    /// Получает название валюты.
    /// </summary>
    public required string Name
    {
        get;
        init;
    }

    /// <summary>
    /// Получает число единиц валюты, для которых указан курс.
    /// </summary>
    public required int Nominal
    {
        get;
        init;
    }

    /// <summary>
    /// Получает стоимость указанного номинала в рублях.
    /// </summary>
    public required decimal RublesPerNominal
    {
        get;
        init;
    }
}
