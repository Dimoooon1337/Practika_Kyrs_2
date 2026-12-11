using System;
using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Соединяет справочники и формирует страницу каталога.
    /// </summary>
    internal static class ProductCatalogQuery
    {
        /// <summary>
        /// Проецирует, сортирует и материализует одну страницу.
        /// </summary>
        /// <param name="filteredProducts">
        /// Товары после применения фильтров.
        /// </param>
        /// <param name="categories">
        /// Справочник категорий.
        /// </param>
        /// <param name="suppliers">
        /// Справочник поставщиков.
        /// </param>
        /// <param name="pageNumber">
        /// Номер страницы, начиная с 1.
        /// </param>
        /// <param name="pageSize">
        /// Количество строк на странице.
        /// </param>
        /// <returns>
        /// Материализованная страница каталога.
        /// </returns>
        internal static List<ProductCatalogItem> CreatePage(
            IEnumerable<Product> filteredProducts,
            IEnumerable<Category> categories,
            IEnumerable<Supplier> suppliers,
            int pageNumber,
            int pageSize)
        {
            // Query syntax: два левых соединения сохраняют
            // товары даже без категории или поставщика.
            var catalog =
                from product in filteredProducts
                join category in categories
                    on product.CategoryId equals category.Id
                    into categoryGroup
                from category in categoryGroup.DefaultIfEmpty()
                join supplier in suppliers
                    on product.SupplierId equals
                        (int?)supplier.Id into supplierGroup
                from supplier in supplierGroup.DefaultIfEmpty()
                select CreateItem(product, category, supplier);

            // Long предотвращает переполнение номера страницы.
            // Исходный снимок имеет не более int.MaxValue строк.
            // Поэтому большее смещение означает пустую страницу.
            long offset = ((long)pageNumber - 1) * pageSize;
            var skipCount = (int)Math.Min(offset, int.MaxValue);

            // OrderBy до Skip/Take задаёт порядок всех строк,
            // чтобы границы страниц не зависели от источника.
            // Id разрешает равенство цены и названия товара.
            // Ранний ToList создал бы лишний список до отбора;
            // здесь материализуется только готовая страница.
            return catalog
                .OrderBy(item => item.Price)
                .ThenBy(item => item.Name)
                .ThenBy(item => item.Id)
                .Skip(skipCount)
                .Take(pageSize)
                .ToList();
        }

        /// <summary>
        /// Создаёт строку каталога с НДС и статусом остатка.
        /// </summary>
        /// <param name="product">Исходный товар.</param>
        /// <param name="category">
        /// Необязательная категория товара.
        /// </param>
        /// <param name="supplier">
        /// Необязательный поставщик товара.
        /// </param>
        /// <returns>
        /// Строка каталога с НДС и статусом остатка.
        /// </returns>
        private static ProductCatalogItem CreateItem(
            Product product,
            Category? category,
            Supplier? supplier)
        {
            decimal priceWithTax = decimal.Round(
                product.Price * 1.2m,
                2,
                MidpointRounding.AwayFromZero);

            string stockStatus = product.StockQuantity switch
            {
                0 => "Нет в наличии",
                <= 5 => "Мало осталось",
                _ => "В наличии"
            };

            return new ProductCatalogItem(
                product.Id,
                product.Name,
                category?.Name ?? "Неизвестная категория",
                supplier?.Name ?? "Не указан",
                product.Price,
                priceWithTax,
                stockStatus,
                product.IsActive);
        }
    }
}
