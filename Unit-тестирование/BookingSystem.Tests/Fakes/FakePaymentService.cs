using System;
using System.Collections.Generic;
using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Имитирует результат оплаты или заданное исключение.
/// </summary>
internal sealed class FakePaymentService : IPaymentService
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private readonly List<string> _calls;

    /// <summary>
    /// Подключает подмену к общему журналу вызовов.
    /// </summary>
    /// <param name="calls">Журнал вызовов.</param>
    public FakePaymentService(List<string> calls)
    {
        _calls = calls;
    }

    /// <summary>
    /// Задаёт возвращаемый результат оплаты.
    /// </summary>
    public bool ShouldSucceed
    {
        get;
        set;
    } = true;

    /// <summary>
    /// Задаёт исключение, выбрасываемое при вызове оплаты.
    /// </summary>
    public Exception? ExceptionToThrow
    {
        get;
        set;
    }

    /// <summary>
    /// Возвращает количество попыток оплаты.
    /// </summary>
    public int ChargeCallCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает почту покупателя из последнего вызова.
    /// </summary>
    public string? LastCustomerEmail
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает сумму последней попытки оплаты.
    /// </summary>
    public decimal LastAmount
    {
        get;
        private set;
    }

    /// <inheritdoc />
    public bool Charge(string customerEmail, decimal amount)
    {
        ChargeCallCount++;
        LastCustomerEmail = customerEmail;
        LastAmount = amount;
        _calls.Add(nameof(Charge));

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return ShouldSucceed;
    }
}
