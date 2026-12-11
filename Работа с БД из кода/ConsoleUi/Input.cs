using System.Globalization;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Читает и проверяет пользовательский ввод.
/// </summary>
public static class Input
{
    /// <summary>
    /// Читает текст из заданного диапазона длин.
    /// </summary>
    /// <param name="label">Подсказка.</param>
    /// <param name="minimum">Минимальная длина.</param>
    /// <param name="maximum">Максимальная длина.</param>
    /// <returns>Текст без пробелов по краям.</returns>
    public static string Text(
        string label,
        int minimum,
        int maximum)
    {
        return Read(
            label,
            text => text,
            text => (text.Length >= minimum)
                && (text.Length <= maximum),
            $"Нужно от {minimum} до {maximum} символов.");
    }

    /// <summary>Читает необязательный текст.</summary>
    /// <param name="label">Подсказка.</param>
    /// <param name="maximum">Максимальная длина.</param>
    /// <returns>Текст или null для пустой строки.</returns>
    public static string? OptionalText(string label, int maximum)
    {
        string text = Text(label, 0, maximum);

        return text.Length == 0 ? null : text;
    }

    /// <summary>Читает целое число из диапазона.</summary>
    /// <param name="label">Подсказка.</param>
    /// <param name="minimum">Нижняя граница.</param>
    /// <param name="maximum">Верхняя граница.</param>
    /// <returns>Целое число.</returns>
    public static int Integer(
        string label,
        int minimum = 1,
        int maximum = int.MaxValue)
    {
        return Read(
            label,
            text => int.TryParse(text, out int value)
                ? value : int.MinValue,
            value => (value >= minimum) && (value <= maximum),
            $"Введите целое от {minimum} до {maximum}.");
    }

    /// <summary>Читает непустой GUID.</summary>
    /// <param name="label">Подсказка.</param>
    /// <returns>Идентификатор игрока.</returns>
    public static Guid Identifier(string label)
    {
        return Read(
            label,
            text => Guid.TryParse(text, out Guid value)
                ? value : Guid.Empty,
            value => value != Guid.Empty,
            "Введите GUID, показанный в списке игроков.");
    }

    /// <summary>Читает неотрицательное decimal(10, 2).</summary>
    /// <param name="label">Подсказка.</param>
    /// <returns>
    /// Значение с двумя знаками после запятой.
    /// </returns>
    public static decimal Amount(string label)
    {
        return Read(
            label,
            ParseAmount,
            value => (value >= 0m)
                && (value <= 99999999.99m)
                && (decimal.Round(value, 2) == value),
            "Введите 0..99999999,99; не более 2 знаков.");
    }

    /// <summary>Читает дату или дату со временем.</summary>
    /// <param name="label">Подсказка.</param>
    /// <returns>Дата с точностью до секунды.</returns>
    public static DateTime Date(string label)
    {
        string[] formats = ["yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss"];

        DateTime? parsedDate = Read<DateTime?>(
            label + " (yyyy-MM-dd или yyyy-MM-ddTHH:mm:ss)",
            text => DateTime.TryParseExact(
                text,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime value) ? value : null,
            value => value.HasValue,
            "Введите корректную дату в указанном формате.");

        return parsedDate.GetValueOrDefault();
    }

    /// <summary>Читает логическое значение.</summary>
    /// <param name="label">Подсказка.</param>
    /// <returns>true для 1 и false для 0.</returns>
    public static bool Boolean(string label)
    {
        return Integer(label + " (1 - да, 0 - нет)", 0, 1) == 1;
    }

    /// <summary>
    /// Разбирает число без разделителей тысяч.
    /// </summary>
    /// <param name="text">Введённое значение.</param>
    /// <returns>Число или отрицательный маркер ошибки.</returns>
    private static decimal ParseAmount(string text)
    {
        string normalized = text.Replace(',', '.');
        const NumberStyles Styles =
            NumberStyles.AllowLeadingSign
            | NumberStyles.AllowDecimalPoint;

        return decimal.TryParse(
            normalized,
            Styles,
            CultureInfo.InvariantCulture,
            out decimal value) ? value : -1m;
    }

    /// <summary>
    /// Повторяет ввод до получения корректного значения.
    /// </summary>
    /// <typeparam name="TValue">Тип результата.</typeparam>
    /// <param name="label">Подсказка.</param>
    /// <param name="parse">Разбор текста.</param>
    /// <param name="isValid">Проверка значения.</param>
    /// <param name="error">Описание ошибки ввода.</param>
    /// <returns>Проверенное значение.</returns>
    private static TValue Read<TValue>(
        string label,
        Func<string, TValue> parse,
        Func<TValue, bool> isValid,
        string error)
    {
        while (true)
        {
            Console.Write(label + ": ");
            string text = Console.ReadLine()?.Trim()
                ?? throw new EndOfStreamException();
            TValue value = parse(text);

            if (isValid(value))
            {
                return value;
            }

            Console.WriteLine(error);
        }
    }
}
