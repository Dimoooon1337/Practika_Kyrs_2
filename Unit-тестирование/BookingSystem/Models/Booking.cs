using System;

namespace BookingSystem.Models;

/// <summary>
/// Содержит результат создания бронирования.
/// </summary>
/// <param name="Id">Идентификатор бронирования.</param>
/// <param name="EventId">Номер мероприятия.</param>
/// <param name="CustomerEmail">Почта покупателя.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="TotalAmount">Общая стоимость.</param>
/// <param name="CreatedAt">Время создания.</param>
/// <param name="Status">Результат оплаты.</param>
public sealed record Booking(
    Guid Id,
    int EventId,
    string CustomerEmail,
    int SeatsCount,
    decimal TotalAmount,
    DateTimeOffset CreatedAt,
    BookingStatus Status);
