
using System;
using System.Text;

Console.WriteLine(CalculateCompoundInterest(1000, 3, 10));

/// <summary>
/// Рассчитывает сложные проценты по годам.
/// </summary>
/// <param name="initialDeposit">
/// Начальная сумма вклада.
/// </param>
/// <param name="years">
/// Количество лет.
/// </param>
/// <param name="interestRate">
/// Годовая процентная ставка.
/// </param>
/// <returns>
/// Строка с накоплениями за каждый год.
/// </returns>
static string CalculateCompoundInterest(
    double initialDeposit,
    int years,
    double interestRate)
{
    // проверка
    if (initialDeposit <= 0 || years <= 0 ||
        interestRate <= 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(initialDeposit),
            "Все значения должны быть положительными.");
    }

    
    var result = new StringBuilder();

    // сумма вклада
    double amount = initialDeposit;

    // по годам
    for (int year = 1; year <= years; year++)
    {
        // проценты
        amount *= 1 + interestRate / 100;

        
        result.AppendLine(
            $"Год {year}: {amount:F2} руб.");
    }


    return result.ToString();
}
