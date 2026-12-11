namespace StoreAnalytics.Models
{
    /// <summary>
    /// Строка каталога для отображения пользователю.
    /// </summary>
    /// <param name="Id">Идентификатор товара.</param>
    /// <param name="Name">Название товара.</param>
    /// <param name="CategoryName">Название категории.</param>
    /// <param name="SupplierName">Название поставщика.</param>
    /// <param name="Price">Цена без НДС.</param>
    /// <param name="PriceWithTax">Цена с НДС 20%.</param>
    /// <param name="StockStatus">Состояние остатка.</param>
    /// <param name="IsActive">Признак активного товара.</param>
    public sealed record ProductCatalogItem(
        int Id,
        string Name,
        string CategoryName,
        string SupplierName,
        decimal Price,
        decimal PriceWithTax,
        string StockStatus,
        bool IsActive);
}
