namespace BookingSystem.Abstractions;

/// <summary>
/// Предоставляет сведения о мероприятии и его местах.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Проверяет существование мероприятия.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <returns>Признак существования.</returns>
    bool Exists(int eventId);

    /// <summary>
    /// Возвращает количество свободных мест.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <returns>Количество свободных мест.</returns>
    int GetAvailableSeats(int eventId);

    /// <summary>
    /// Резервирует указанное количество мест.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <param name="seatsCount">Количество мест.</param>
    void ReserveSeats(int eventId, int seatsCount);

    /// <summary>
    /// Освобождает ранее зарезервированные места.
    /// </summary>
    /// <param name="eventId">Номер мероприятия.</param>
    /// <param name="seatsCount">Количество мест.</param>
    void ReleaseSeats(int eventId, int seatsCount);
}
