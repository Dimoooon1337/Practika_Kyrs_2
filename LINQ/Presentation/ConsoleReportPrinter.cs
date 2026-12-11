using System;
using System.Collections.Generic;
using StoreAnalytics.Models;

namespace StoreAnalytics.Presentation
{
    /// <summary>
    /// Отображает готовые отчёты без расчётов аналитики.
    /// </summary>
    internal static class ConsoleReportPrinter
    {
        /// <summary>
        /// Выводит общий отчёт, каталог, категории и продажи.
        /// </summary>
        /// <param name="report">Готовый отчёт магазина.</param>
        internal static void Print(StoreAnalyticsReport report)
        {
            Console.WriteLine("АНАЛИТИКА ИНТЕРНЕТ-МАГАЗИНА");
            Console.WriteLine(
                $"Всего товаров: {report.TotalProducts}");
            Console.WriteLine(
                $"Активных: {report.ActiveProducts}");
            Console.WriteLine(
                $"Без остатка: {report.OutOfStockProducts}");
            Console.WriteLine(
                "Стоимость запасов: " +
                $"{report.TotalStockValue:N2}");
            Console.WriteLine("Средняя цена активного товара: " +
                FormatPrice(report.AverageActiveProductPrice));

            PrintCatalog(report.CatalogPage);
            PrintCategories(report.Categories);
            PrintSales(report.TopSellingProducts);
        }

        /// <summary>
        /// Выводит строки выбранной страницы каталога.
        /// </summary>
        /// <param name="items">
        /// Строки выбранной страницы каталога.
        /// </param>
        private static void PrintCatalog(
            IReadOnlyList<ProductCatalogItem> items)
        {
            Console.WriteLine();
            Console.WriteLine("СТРАНИЦА КАТАЛОГА");

            if (items.Count == 0)
            {
                Console.WriteLine("Страница каталога пуста.");
            }

            foreach (ProductCatalogItem item in items)
            {
                Console.WriteLine($"#{item.Id} {item.Name}");
                Console.WriteLine(
                    $"  Категория: {item.CategoryName}; " +
                    $"поставщик: {item.SupplierName}");
                Console.WriteLine(
                    $"  Цена: {item.Price:N2}; " +
                    $"с НДС: {item.PriceWithTax:N2}; " +
                    $"{item.StockStatus}");
            }
        }

        /// <summary>
        /// Выводит агрегаты каждой категории.
        /// </summary>
        /// <param name="categories">
        /// Справочник категорий.
        /// </param>
        private static void PrintCategories(
            IEnumerable<CategoryStockReport> categories)
        {
            Console.WriteLine();
            Console.WriteLine("ОСТАТКИ ПО КАТЕГОРИЯМ");

            foreach (CategoryStockReport category in categories)
            {
                Console.WriteLine(category.CategoryName);
                Console.WriteLine(
                    $"  Товаров: {category.ProductCount}; " +
                    "активных: " +
                    $"{category.ActiveProductCount}; " +
                    "в наличии: " +
                    $"{category.InStockProductCount}");
                Console.WriteLine(
                    $"  Остаток: " +
                    $"{category.TotalStockQuantity}; " +
                    $"стоимость: {category.TotalStockValue:N2}");
                Console.WriteLine("  Средняя / мин. / макс.: " +
                    FormatPrice(category.AveragePrice) + " / " +
                    FormatPrice(category.MinPrice) + " / " +
                    FormatPrice(category.MaxPrice));
            }
        }

        /// <summary>
        /// Выводит готовый рейтинг продаж.
        /// </summary>
        /// <param name="sales">Готовый рейтинг продаж.</param>
        private static void PrintSales(
            IEnumerable<ProductSalesReport> sales)
        {
            Console.WriteLine();
            Console.WriteLine("ТОП-5 ПО ПРОДАЖАМ");

            foreach (ProductSalesReport sale in sales)
            {
                Console.WriteLine(
                    $"#{sale.ProductId} {sale.ProductName}: " +
                    $"продано {sale.TotalQuantity}; " +
                    $"заказов {sale.OrdersCount}; " +
                    $"выручка {sale.Revenue:N2}");
            }
        }

        /// <summary>
        /// Показывает отсутствие nullable-агрегата явно.
        /// </summary>
        /// <param name="price">
        /// Необязательное значение цены.
        /// </param>
        /// <returns>
        /// Цена для вывода или текст об отсутствии.
        /// </returns>
        private static string FormatPrice(decimal? price)
        {
            return price?.ToString("N2") ?? "нет данных";
        }
    }
}
