using System;

namespace BookingSystem.Abstractions;

/// <summary>
/// Создаёт идентификаторы бронирований.
/// </summary>
public interface IBookingIdGenerator
{
    /// <summary>
    /// Возвращает идентификатор нового бронирования.
    /// </summary>
    /// <returns>Идентификатор бронирования.</returns>
    Guid Create();
}
