namespace StoreAnalytics.Models
{
    /// <summary>
    /// Позиция заказа с ценой на момент продажи.
    /// </summary>
    /// <param name="ProductId">Идентификатор товара.</param>
    /// <param name="Quantity">Количество единиц.</param>
    /// <param name="UnitPrice">Цена продажи единицы.</param>
    public sealed record OrderItem(
        int ProductId,
        int Quantity,
        decimal UnitPrice);
}
