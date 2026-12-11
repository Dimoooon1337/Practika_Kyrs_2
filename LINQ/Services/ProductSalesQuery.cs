using System.Collections.Generic;
using System.Linq;
using StoreAnalytics.Models;

namespace StoreAnalytics.Services
{
    /// <summary>
    /// Строит рейтинг товаров по историческим ценам продаж.
    /// </summary>
    internal static class ProductSalesQuery
    {
        /// <summary>
        /// Возвращает не более пяти лидеров продаж.
        /// </summary>
        /// <param name="orders">Исходные заказы.</param>
        /// <param name="products">Исходные товары.</param>
        /// <returns>Не более пяти лидеров продаж.</returns>
        internal static List<ProductSalesReport> CreateTopFive(
            IEnumerable<Order> orders,
            IEnumerable<Product> products)
        {
            // Select сохранил бы последовательности внутри
            // заказов. SelectMany разворачивает их в строки.
            var orderLines = orders.SelectMany(
                order => order.Items.Select(item => new
                {
                    OrderId = order.Id,
                    OrderDate = order.CreatedAt,
                    ProductId = item.ProductId,
                    item.Quantity,
                    item.UnitPrice,
                    LineTotal = item.Quantity * item.UnitPrice
                }));

            // Join оставляет только совпавшие строки и товары.
            // Товар без покупок не имеет строк для соединения
            // и поэтому не попадёт в рейтинг.
            var sales = orderLines.Join(
                products,
                line => line.ProductId,
                product => product.Id,
                (line, product) => new
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    line.OrderId,
                    line.Quantity,
                    line.LineTotal
                });

            // Distinct нужен, если товар записан несколько раз
            // в одном заказе: заказ считается только один раз.
            return sales
                .GroupBy(sale => new
                {
                    sale.ProductId,
                    sale.ProductName
                })
                .Select(group => new ProductSalesReport(
                    group.Key.ProductId,
                    group.Key.ProductName,
                    group.Sum(item => item.Quantity),
                    group.Select(item => item.OrderId)
                        .Distinct()
                        .Count(),
                    group.Sum(item => item.LineTotal)))
                .OrderByDescending(report => report.Revenue)
                .ThenByDescending(report => report.TotalQuantity)
                .ThenBy(report => report.ProductName)
                .ThenBy(report => report.ProductId)
                .Take(5)
                .ToList();
        }
    }
}
