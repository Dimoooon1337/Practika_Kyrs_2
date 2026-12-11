using System;
using System.Collections.Generic;
using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Возвращает заданный идентификатор без случайных чисел.
/// </summary>
internal sealed class FakeBookingIdGenerator
    : IBookingIdGenerator
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private readonly List<string> _calls;

    /// <summary>
    /// Подключает подмену к общему журналу вызовов.
    /// </summary>
    /// <param name="calls">Журнал вызовов.</param>
    public FakeBookingIdGenerator(List<string> calls)
    {
        _calls = calls;
    }

    /// <summary>
    /// Задаёт возвращаемый идентификатор.
    /// </summary>
    public Guid BookingId
    {
        get;
        set;
    }

    /// <summary>
    /// Возвращает количество запросов идентификатора.
    /// </summary>
    public int CreateCallCount
    {
        get;
        private set;
    }

    /// <inheritdoc />
    public Guid Create()
    {
        CreateCallCount++;
        _calls.Add("CreateId");

        return BookingId;
    }
}
