using System;
using System.Globalization;
using System.Text;
using StoreAnalytics.Data;
using StoreAnalytics.Models;
using StoreAnalytics.Presentation;
using StoreAnalytics.Services;

namespace StoreAnalytics
{
    /// <summary>
    /// Формирует и выводит аналитику интернет-магазина.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Создаёт данные и выполняет требования задания.
        /// </summary>
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("ru-RU");

            Category[] categories =
                TestDataFactory.CreateCategories();
            Supplier[] suppliers =
                TestDataFactory.CreateSuppliers();
            Product[] products =
                TestDataFactory.CreateProducts();
            Order[] orders = TestDataFactory.CreateOrders();

            StoreAnalyticsReport report =
                StoreAnalyticsService.BuildReport(
                    categories,
                    suppliers,
                    products,
                    orders,
                    minPrice: null,
                    maxPrice: null,
                    categoryId: null,
                    searchText: null,
                    pageNumber: 1,
                    pageSize: 5);

            ConsoleReportPrinter.Print(report);
        }
    }
}
