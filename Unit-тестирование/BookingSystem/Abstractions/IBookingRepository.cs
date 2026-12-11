using BookingSystem.Models;

namespace BookingSystem.Abstractions;

/// <summary>
/// Сохраняет результаты бронирования.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Сохраняет переданное бронирование.
    /// </summary>
    /// <param name="booking">Данные бронирования.</param>
    void Save(Booking booking);
}
