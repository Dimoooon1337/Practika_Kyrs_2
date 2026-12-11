namespace StoreAnalytics.Models
{
    /// <summary>
    /// Итог продаж одного товара.
    /// </summary>
    /// <param name="ProductId">Идентификатор товара.</param>
    /// <param name="ProductName">Название товара.</param>
    /// <param name="TotalQuantity">Проданное количество.</param>
    /// <param name="OrdersCount">
    /// Число уникальных заказов.
    /// </param>
    /// <param name="Revenue">Выручка по ценам заказов.</param>
    public sealed record ProductSalesReport(
        int ProductId,
        string ProductName,
        int TotalQuantity,
        int OrdersCount,
        decimal Revenue);
}
