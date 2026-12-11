namespace BookingSystem.Models;

/// <summary>
/// Содержит входные данные для бронирования.
/// </summary>
/// <param name="EventId">Номер мероприятия.</param>
/// <param name="CustomerEmail">Почта покупателя.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="PricePerSeat">Цена одного места.</param>
public sealed record BookingRequest(
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal PricePerSeat);
