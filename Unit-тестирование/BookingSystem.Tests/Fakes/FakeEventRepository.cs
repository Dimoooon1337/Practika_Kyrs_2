using System.Collections.Generic;
using BookingSystem.Abstractions;

namespace BookingSystem.Tests.Fakes;

/// <summary>
/// Имитирует мероприятие и хранит сведения о вызовах.
/// </summary>
internal sealed class FakeEventRepository : IEventRepository
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private readonly List<string> _calls;

    /// <summary>
    /// Подключает подмену к общему журналу вызовов.
    /// </summary>
    /// <param name="calls">Журнал вызовов.</param>
    public FakeEventRepository(List<string> calls)
    {
        _calls = calls;
    }

    /// <summary>
    /// Задаёт существование мероприятия.
    /// </summary>
    public bool EventExists
    {
        get;
        set;
    } = true;

    /// <summary>
    /// Задаёт и хранит текущее количество свободных мест.
    /// </summary>
    public int AvailableSeats
    {
        get;
        set;
    } = 20;

    /// <summary>
    /// Возвращает число проверок существования.
    /// </summary>
    public int ExistsCallCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает число запросов свободных мест.
    /// </summary>
    public int AvailableSeatsCallCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает число вызовов резервирования.
    /// </summary>
    public int ReserveCallCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает число вызовов освобождения мест.
    /// </summary>
    public int ReleaseCallCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает номер проверенного мероприятия.
    /// </summary>
    public int CheckedEventId
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает номер мероприятия в запросе мест.
    /// </summary>
    public int AvailabilityEventId
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает номер мероприятия при резервировании.
    /// </summary>
    public int ReservedEventId
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает зарезервированное количество мест.
    /// </summary>
    public int ReservedSeatsCount
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает номер мероприятия при освобождении.
    /// </summary>
    public int ReleasedEventId
    {
        get;
        private set;
    }

    /// <summary>
    /// Возвращает освобождённое количество мест.
    /// </summary>
    public int ReleasedSeatsCount
    {
        get;
        private set;
    }

    /// <inheritdoc />
    public bool Exists(int eventId)
    {
        ExistsCallCount++;
        CheckedEventId = eventId;
        _calls.Add(nameof(Exists));

        return EventExists;
    }

    /// <inheritdoc />
    public int GetAvailableSeats(int eventId)
    {
        AvailableSeatsCallCount++;
        AvailabilityEventId = eventId;
        _calls.Add(nameof(GetAvailableSeats));

        return AvailableSeats;
    }

    /// <inheritdoc />
    public void ReserveSeats(int eventId, int seatsCount)
    {
        ReserveCallCount++;
        ReservedEventId = eventId;
        ReservedSeatsCount = seatsCount;
        AvailableSeats -= seatsCount;
        _calls.Add(nameof(ReserveSeats));
    }

    /// <inheritdoc />
    public void ReleaseSeats(int eventId, int seatsCount)
    {
        ReleaseCallCount++;
        ReleasedEventId = eventId;
        ReleasedSeatsCount = seatsCount;
        AvailableSeats += seatsCount;
        _calls.Add(nameof(ReleaseSeats));
    }
}
