namespace BookingSystem.Models;

/// <summary>
/// Описывает результат оплаты бронирования.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Оплата прошла, бронирование подтверждено.
    /// </summary>
    Confirmed,

    /// <summary>
    /// Оплата отклонена, места освобождены.
    /// </summary>
    PaymentFailed
}
