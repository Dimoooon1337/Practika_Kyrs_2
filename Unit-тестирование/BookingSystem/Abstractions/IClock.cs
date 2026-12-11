using System;

namespace BookingSystem.Abstractions;

/// <summary>
/// Предоставляет время независимо от системных часов.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Возвращает текущее время в UTC.
    /// </summary>
    DateTimeOffset UtcNow
    {
        get;
    }
}
