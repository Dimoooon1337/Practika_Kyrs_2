using System;

namespace StoreAnalytics.Models
{
    /// <summary>
    /// Товар с текущей ценой и складским остатком.
    /// </summary>
    /// <param name="Id">Уникальный идентификатор.</param>
    /// <param name="Name">Название товара.</param>
    /// <param name="CategoryId">Идентификатор категории.</param>
    /// <param name="SupplierId">
    /// Необязательный поставщик.
    /// </param>
    /// <param name="Price">Текущая цена.</param>
    /// <param name="StockQuantity">Остаток на складе.</param>
    /// <param name="IsActive">Признак активного товара.</param>
    /// <param name="CreatedAt">Дата добавления товара.</param>
    public sealed record Product(
        int Id,
        string Name,
        int CategoryId,
        int? SupplierId,
        decimal Price,
        int StockQuantity,
        bool IsActive,
        DateTime CreatedAt);
}
