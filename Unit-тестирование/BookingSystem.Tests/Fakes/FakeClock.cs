using System;
using System.Collections.Generic;
using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Возвращает фиксированное время без системных часов.
/// </summary>
internal sealed class FakeClock : IClock
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private readonly List<string> _calls;

    /// <summary>
    /// Подключает подмену к общему журналу вызовов.
    /// </summary>
    /// <param name="calls">Журнал вызовов.</param>
    public FakeClock(List<string> calls)
    {
        _calls = calls;
    }

    /// <summary>
    /// Задаёт время, возвращаемое сервису.
    /// </summary>
    public DateTimeOffset FixedUtcNow
    {
        get;
        set;
    }

    /// <summary>
    /// Возвращает количество обращений ко времени.
    /// </summary>
    public int ReadCallCount
    {
        get;
        private set;
    }

    /// <inheritdoc />
    public DateTimeOffset UtcNow
    {
        get
        {
            ReadCallCount++;
            _calls.Add(nameof(UtcNow));

            return FixedUtcNow;
        }
    }
}
