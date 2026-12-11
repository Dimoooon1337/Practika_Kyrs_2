namespace StoreAnalytics.Models
{
    /// <summary>
    /// Показатели запасов одной категории.
    /// </summary>
    /// <param name="CategoryName">Название категории.</param>
    /// <param name="ProductCount">Количество товаров.</param>
    /// <param name="ActiveProductCount">Активные товары.</param>
    /// <param name="InStockProductCount">
    /// Товары в наличии.
    /// </param>
    /// <param name="TotalStockQuantity">
    /// Суммарный остаток.
    /// </param>
    /// <param name="TotalStockValue">Стоимость запасов.</param>
    /// <param name="AveragePrice">Средняя цена или null.</param>
    /// <param name="MinPrice">Минимальная цена или null.</param>
    /// <param name="MaxPrice">
    /// Максимальная цена или null.
    /// </param>
    public sealed record CategoryStockReport(
        string CategoryName,
        int ProductCount,
        int ActiveProductCount,
        int InStockProductCount,
        int TotalStockQuantity,
        decimal TotalStockValue,
        decimal? AveragePrice,
        decimal? MinPrice,
        decimal? MaxPrice);
}
