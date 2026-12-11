using System.Collections.Generic;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Итоговый отчёт и выбранная страница каталога.
    /// </summary>
    /// <param name="TotalProducts">Все товары.</param>
    /// <param name="ActiveProducts">Активные товары.</param>
    /// <param name="OutOfStockProducts">
    /// Товары без остатка.
    /// </param>
    /// <param name="TotalStockValue">
    /// Стоимость всех запасов.
    /// </param>
    /// <param name="AverageActiveProductPrice">
    /// Средняя цена активных товаров или null.
    /// </param>
    /// <param name="CatalogPage">Страница каталога.</param>
    /// <param name="Categories">Остатки всех категорий.</param>
    /// <param name="TopSellingProducts">
    /// Пять лидеров продаж.
    /// </param>
    public sealed record StoreAnalyticsReport(
        int TotalProducts,
        int ActiveProducts,
        int OutOfStockProducts,
        decimal TotalStockValue,
        decimal? AverageActiveProductPrice,
        IReadOnlyList<ProductCatalogItem> CatalogPage,
        IReadOnlyList<CategoryStockReport> Categories,
        IReadOnlyList<ProductSalesReport> TopSellingProducts);
}
