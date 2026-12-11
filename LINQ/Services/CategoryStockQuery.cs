using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Рассчитывает запасы по всем известным категориям.
    /// </summary>
    internal static class CategoryStockQuery
    {
        /// <summary>
        /// Сохраняет пустые категории через GroupJoin.
        /// </summary>
        /// <param name="categories">
        /// Справочник категорий.
        /// </param>
        /// <param name="products">Исходные товары.</param>
        /// <returns>
        /// Отсортированные отчёты всех категорий.
        /// </returns>
        internal static List<CategoryStockReport> Create(
            IEnumerable<Category> categories,
            IEnumerable<Product> products)
        {
            return categories
                .GroupJoin(
                    products,
                    category => category.Id,
                    product => product.CategoryId,
                    (category, categoryProducts) =>
                        CreateItem(category, categoryProducts))
                .OrderBy(report => report.CategoryName)
                .ToList();
        }

        /// <summary>
        /// Рассчитывает агрегаты одной группы товаров.
        /// </summary>
        /// <param name="category">Категория товаров.</param>
        /// <param name="categoryProducts">
        /// Товары одной категории.
        /// </param>
        /// <returns>
        /// Показатели запасов одной категории.
        /// </returns>
        private static CategoryStockReport CreateItem(
            Category category,
            IEnumerable<Product> categoryProducts)
        {
            // GroupJoin предоставляет повторно читаемую группу.
            // Decimal? даёт null для пустой категории.
            var prices = categoryProducts
                .Select(product => (decimal?)product.Price);

            return new CategoryStockReport(
                category.Name,
                categoryProducts.Count(),
                categoryProducts.Count(
                    product => product.IsActive),
                categoryProducts.Count(
                    product => product.StockQuantity > 0),
                categoryProducts.Sum(
                    product => product.StockQuantity),
                categoryProducts.Sum(product =>
                    product.Price * product.StockQuantity),
                prices.Average(),
                prices.Min(),
                prices.Max());
        }
    }
}
