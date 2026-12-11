using System.Collections.Generic;
using BookingSystem.Abstractions;
using BookingSystem.Models;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Хранит последнее бронирование только в памяти.
/// </summary>
internal sealed class FakeBookingRepository : IBookingRepository
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private readonly List<string> _calls;

    /// <summary>
    /// Подключает подмену к общему журналу вызовов.
    /// </summary>
    /// <param name="calls">Журнал вызовов.</param>
    public FakeBookingRepository(List<string> calls)
    {
        _calls = calls;
    }

    /// <summary>
    /// Возвращает последнее сохранённое бронирование.
    /// </summary>
    public Booking? SavedBooking
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает количество сохранений.
    /// </summary>
    public int SaveCallCount
    {
        get;
        private set;
    }

    /// <inheritdoc />
    public void Save(Booking booking)
    {
        SaveCallCount++;
        SavedBooking = booking;
        _calls.Add(nameof(Save));
    }
}
