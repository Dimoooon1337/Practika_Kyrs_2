using System;
using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Собирает отчёт из независимых запросов к данным.
    /// </summary>
    public static class StoreAnalyticsService
    {
        /// <summary>
        /// Проверяет данные и формирует аналитику магазина.
        /// </summary>
        /// <param name="categories">
        /// Справочник категорий.
        /// </param>
        /// <param name="suppliers">
        /// Справочник поставщиков.
        /// </param>
        /// <param name="products">Все товары магазина.</param>
        /// <param name="orders">Все заказы магазина.</param>
        /// <param name="minPrice">
        /// Минимальная цена включительно.
        /// </param>
        /// <param name="maxPrice">
        /// Максимальная цена включительно.
        /// </param>
        /// <param name="categoryId">
        /// Необязательная категория.
        /// </param>
        /// <param name="searchText">
        /// Фрагмент названия товара.
        /// </param>
        /// <param name="pageNumber">Номер страницы от 1.</param>
        /// <param name="pageSize">Число строк страницы.</param>
        /// <returns>Материализованный итоговый отчёт.</returns>
        /// <exception cref="ArgumentNullException">
        /// Входная последовательность равна null.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Номер или размер страницы меньше 1.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Диапазон цен или исходные данные некорректны.
        /// </exception>
        public static StoreAnalyticsReport BuildReport(
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            IEnumerable<Product> products,
            IEnumerable<Order> orders,
            decimal? minPrice,
            decimal? maxPrice,
            int? categoryId,
            string? searchText,
            int pageNumber,
            int pageSize)
        {
            ArgumentNullException.ThrowIfNull(categories);
            ArgumentNullException.ThrowIfNull(suppliers);
            ArgumentNullException.ThrowIfNull(products);
            ArgumentNullException.ThrowIfNull(orders);

            ReportValidator.ValidateOptions(
                minPrice, maxPrice, pageNumber, pageSize);

            // Каждый IEnumerable читается из источника один раз.
            // Снимки нужны для проверки всех данных и нескольких
            // отчётов, в том числе для одноразового источника.
            // Это не промежуточная материализация каталога.
            categories = categories.ToArray();
            suppliers = suppliers.ToArray();
            products = products.ToArray();
            orders = orders.ToArray();

            ReportValidator.ValidateData(products, orders);

            IEnumerable<Product> filteredProducts = products;

            filteredProducts = filteredProducts.Where(
                product => product.IsActive);

            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(
                    product => product.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(
                    product => product.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                filteredProducts = filteredProducts.Where(
                    product =>
                        product.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredProducts = filteredProducts.Where(
                    product => product.Name.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase));
            }

            filteredProducts = filteredProducts.Where(
                product => product.StockQuantity > 0);

            List<ProductCatalogItem> catalogPage =
                ProductCatalogQuery.CreatePage(
                    filteredProducts,
                    categories,
                    suppliers,
                    pageNumber,
                    pageSize);

            bool hasOutOfStockProducts = products.Any(
                product => product.StockQuantity == 0);

            // Если Any вернул false, счётчик сразу равен 0.
            int outOfStockProducts = hasOutOfStockProducts
                ? products.Count(
                    product => product.StockQuantity == 0)
                : 0;

            decimal? averageActivePrice = products
                .Where(product => product.IsActive)
                .Select(product => (decimal?)product.Price)
                .Average();

            return new StoreAnalyticsReport(
                products.Count(),
                products.Count(product => product.IsActive),
                outOfStockProducts,
                products.Sum(product =>
                    product.Price * product.StockQuantity),
                averageActivePrice,
                catalogPage,
                CategoryStockQuery.Create(categories, products),
                ProductSalesQuery.CreateTopFive(
                    orders, products));
        }
    }
}
