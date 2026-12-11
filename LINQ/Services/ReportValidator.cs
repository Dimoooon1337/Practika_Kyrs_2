using System;
using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Проверяет параметры и исходные данные отчёта.
    /// </summary>
    internal static class ReportValidator
    {
        /// <summary>
        /// Проверяет диапазон цен и параметры страницы.
        /// </summary>
        /// <param name="minPrice">
        /// Минимальная цена включительно.
        /// </param>
        /// <param name="maxPrice">
        /// Максимальная цена включительно.
        /// </param>
        /// <param name="pageNumber">
        /// Номер страницы, начиная с 1.
        /// </param>
        /// <param name="pageSize">
        /// Количество строк на странице.
        /// </param>
        internal static void ValidateOptions(
            decimal? minPrice,
            decimal? maxPrice,
            int pageNumber,
            int pageSize)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageNumber),
                    "Номер страницы должен быть не меньше 1.");
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    "Размер страницы должен быть не меньше 1.");
            }

            if (minPrice > maxPrice)
            {
                throw new ArgumentException(
                    "Минимальная цена больше максимальной.",
                    nameof(minPrice));
            }
        }

        /// <summary>
        /// Проверяет товары и все строки заказов до расчётов.
        /// </summary>
        /// <param name="products">Исходные товары.</param>
        /// <param name="orders">Исходные заказы.</param>
        internal static void ValidateData(
            IEnumerable<Product> products,
            IEnumerable<Order> orders)
        {
            bool allPricesNonNegative = products.All(
                product => product.Price >= 0m);

            // All возвращает true и для пустого набора.
            // Значение false запрещает формирование отчёта.
            if (!allPricesNonNegative)
            {
                Product invalidProduct = products.First(
                    product => product.Price < 0m);

                throw new ArgumentException(
                    $"Товар {invalidProduct.Id}: цена < 0.",
                    nameof(products));
            }

            Product? invalidStock = products.FirstOrDefault(
                product => product.StockQuantity < 0);

            if (invalidStock is not null)
            {
                throw new ArgumentException(
                    $"Товар {invalidStock.Id}: остаток < 0.",
                    nameof(products));
            }

            foreach (Order order in orders)
            {
                OrderItem? invalidItem = order.Items
                    .FirstOrDefault(item =>
                        (item.Quantity <= 0) ||
                        (item.UnitPrice < 0m));

                if (invalidItem is not null)
                {
                    throw new ArgumentException(
                        $"Заказ {order.Id}, товар " +
                        $"{invalidItem.ProductId}: " +
                        "Quantity должен быть > 0, " +
                        "UnitPrice должен быть >= 0.",
                        nameof(orders));
                }
            }
        }
    }
}
