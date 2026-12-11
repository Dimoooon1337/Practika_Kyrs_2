using System;
using System.Collections.Generic;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Заказ покупателя.
    /// </summary>
    /// <param name="Id">Уникальный идентификатор заказа.</param>
    /// <param name="CustomerId">
    /// Идентификатор покупателя.
    /// </param>
    /// <param name="CreatedAt">Дата заказа.</param>
    /// <param name="Items">Позиции заказа.</param>
    public sealed record Order(
        int Id,
        int CustomerId,
        DateTime CreatedAt,
        IReadOnlyList<OrderItem> Items);
}
