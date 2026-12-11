using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using HttpRequests.Models;

namespace HttpRequests.Parsing;

/// <summary>
/// Преобразует XML ЦБ в таблицу курсов валют.
/// </summary>
internal static class ExchangeRateXmlParser
{
    /// <summary>
    /// Читает XML с учётом его кодировки и формата чисел.
    /// </summary>
    /// <param name="stream">Поток исходного XML.</param>
    /// <returns>Дата и курсы из ответа ЦБ.</returns>
    public static ExchangeRateTable Parse(Stream stream)
    {
        Encoding.RegisterProvider(
            CodePagesEncodingProvider.Instance);

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };
        using XmlReader reader = XmlReader.Create(
            stream,
            settings);
        XDocument document = XDocument.Load(reader);
        XElement root = document.Element("ValCurs")
            ?? throw new InvalidDataException(
                "Ответ ЦБ не содержит ValCurs.");
        string dateText = root.Attribute("Date")?.Value
            ?? throw new InvalidDataException(
                "Ответ ЦБ не содержит дату курсов.");
        var rates = new List<ExchangeRate>();
        CultureInfo culture =
            CultureInfo.GetCultureInfo("ru-RU");

        foreach (XElement element in root.Elements("Valute"))
        {
            rates.Add(new ExchangeRate
            {
                CurrencyCode = ReadValue(element, "CharCode"),
                Name = ReadValue(element, "Name"),
                Nominal = int.Parse(
                    ReadValue(element, "Nominal"),
                    CultureInfo.InvariantCulture),
                RublesPerNominal = decimal.Parse(
                    ReadValue(element, "Value"),
                    culture)
            });
        }

        if (rates.Count == 0)
        {
            throw new InvalidDataException(
                "ЦБ вернул пустой список курсов.");
        }

        return new ExchangeRateTable
        {
            EffectiveDate = DateOnly.ParseExact(
                dateText,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture),
            Rates = rates
        };
    }

    /// <summary>
    /// Читает обязательный дочерний элемент.
    /// </summary>
    /// <param name="element">Элемент валюты.</param>
    /// <param name="name">Название дочернего элемента.</param>
    /// <returns>Текстовое значение элемента.</returns>
    private static string ReadValue(
        XElement element,
        string name)
    {
        return element.Element(name)?.Value
            ?? throw new InvalidDataException(
                $"В XML отсутствует элемент {name}.");
    }
}
