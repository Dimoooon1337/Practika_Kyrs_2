namespace BookingSystem.Abstractions;

/// <summary>
/// Выполняет оплату бронирования.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Пытается списать указанную сумму.
    /// </summary>
    /// <param name="customerEmail">Почта покупателя.</param>
    /// <param name="amount">Сумма оплаты.</param>
    /// <returns>Признак успешной оплаты.</returns>
    bool Charge(string customerEmail, decimal amount);
}
