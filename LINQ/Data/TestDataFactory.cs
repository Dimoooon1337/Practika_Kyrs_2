using System;
using StoreAnalytics.Models;

namespace StoreAnalytics.Data
{
    /// <summary>
    /// Создаёт воспроизводимые учебные данные магазина.
    /// </summary>
    public static class TestDataFactory
    {
        /// <summary>
        /// Создаёт пять категорий, включая пустую.
        /// </summary>
        /// <returns>
        /// Категории, включая категорию без товаров.
        /// </returns>
        public static Category[] CreateCategories()
        {
            return new Category[]
            {
                new Category(1, "Электроника"),
                new Category(2, "Дом"),
                new Category(3, "Книги"),
                new Category(4, "Спорт"),
                new Category(5, "Сад")
            };
        }

        /// <summary>
        /// Создаёт пять поставщиков; у пятого товаров нет.
        /// </summary>
        /// <returns>
        /// Поставщики, включая поставщика без товаров.
        /// </returns>
        public static Supplier[] CreateSuppliers()
        {
            return new Supplier[]
            {
                new Supplier(1, "ТехноМир", 4.8m),
                new Supplier(2, "Уют", 4.5m),
                new Supplier(3, "Книжный дом", 4.9m),
                new Supplier(4, "СпортОпт", 4.6m),
                new Supplier(5, "Садовый центр", 4.2m)
            };
        }

        /// <summary>
        /// Создаёт товары с граничными случаями для запросов.
        /// </summary>
        /// <returns>
        /// Товары для проверки граничных случаев.
        /// </returns>
        public static Product[] CreateProducts()
        {
            var createdAt = new DateTime(2026, 1, 15);

            return new Product[]
            {
                new Product(
                    1, "Ноутбук", 1, 1,
                    120_000m, 3, true, createdAt),
                new Product(
                    2, "Смартфон", 1, 1,
                    60_000m, 8, true, createdAt),
                new Product(
                    3, "Мышь", 1, 1,
                    1_500m, 20, true, createdAt),
                new Product(
                    4, "Клавиатура", 1, 1,
                    3_500m, 6, true, createdAt),
                new Product(
                    5, "Мышь", 1, 1,
                    1_500m, 4, true, createdAt),
                new Product(
                    6, "Чайник", 2, 2,
                    2_500m, 10, true, createdAt),
                new Product(
                    7, "Тостер", 2, 2,
                    3_500m, 0, true, createdAt),
                new Product(
                    8, "Блендер", 2, 2,
                    4_500m, 4, false, createdAt),
                new Product(
                    9, "Лампа", 2, 2,
                    500m, 5, true, createdAt),
                new Product(
                    10, "Термокружка", 2, null,
                    999.99m, 2, true, createdAt),
                new Product(
                    11, "C# для начинающих", 3, 3,
                    1_000m, 12, true, createdAt),
                new Product(
                    12, "LINQ на практике", 3, 3,
                    1_000m, 7, true, createdAt),
                new Product(
                    13, "Алгоритмы", 3, 3,
                    750m, 15, true, createdAt),
                new Product(
                    14, "Чистый код", 3, 3,
                    1_500m, 6, true, createdAt),
                new Product(
                    15, "Справочник C#", 3, 3,
                    499.99m, 9, true, createdAt),
                new Product(
                    16, "Мяч", 4, 4,
                    1_000m, 15, true, createdAt),
                new Product(
                    17, "Коврик", 4, 4,
                    1_500m, 12, true, createdAt),
                new Product(
                    18, "Гантели", 4, 4,
                    3_000m, 6, true, createdAt),
                new Product(
                    19, "Бутылка", 4, null,
                    500m, 0, true, createdAt),
                new Product(
                    20, "Скакалка", 4, 4,
                    500m, 5, true, createdAt),
                new Product(
                    21, "Подарочная упаковка", 99, 99,
                    250m, 1, true, createdAt),
                new Product(
                    22, "Наклейка", 2, null,
                    0m, 10, true, createdAt)
            };
        }

        /// <summary>
        /// Создаёт восемь заказов с 25 строками.
        /// </summary>
        /// <returns>
        /// Заказы с фиксированными датами и ценами.
        /// </returns>
        public static Order[] CreateOrders()
        {
            var createdAt = new DateTime(2026, 2, 1);

            // В первом заказе у товара 3 две отдельные строки.
            // Это позволяет увидеть необходимость Distinct.
            return new Order[]
            {
                new Order(1, 101, createdAt, new OrderItem[]
                {
                    new OrderItem(1, 1, 115_000m),
                    new OrderItem(3, 2, 1_400m),
                    new OrderItem(3, 1, 1_300m),
                    new OrderItem(11, 1, 950m)
                }),
                new Order(2, 102, createdAt.AddDays(1),
                    new OrderItem[]
                    {
                        new OrderItem(2, 1, 58_000m),
                        new OrderItem(3, 1, 1_450m),
                        new OrderItem(12, 2, 900m)
                    }),
                new Order(3, 101, createdAt.AddDays(2),
                    new OrderItem[]
                    {
                        new OrderItem(6, 2, 2_400m),
                        new OrderItem(9, 3, 450m),
                        new OrderItem(13, 1, 700m)
                    }),
                new Order(4, 103, createdAt.AddDays(3),
                    new OrderItem[]
                    {
                        new OrderItem(1, 1, 118_000m),
                        new OrderItem(4, 1, 3_300m),
                        new OrderItem(14, 2, 1_400m)
                    }),
                new Order(5, 104, createdAt.AddDays(4),
                    new OrderItem[]
                    {
                        new OrderItem(16, 4, 950m),
                        new OrderItem(17, 2, 1_400m),
                        new OrderItem(18, 1, 2_900m)
                    }),
                new Order(6, 102, createdAt.AddDays(5),
                    new OrderItem[]
                    {
                        new OrderItem(2, 2, 59_000m),
                        new OrderItem(3, 3, 1_500m),
                        new OrderItem(10, 1, 950m)
                    }),
                new Order(7, 105, createdAt.AddDays(6),
                    new OrderItem[]
                    {
                        new OrderItem(6, 1, 2_500m),
                        new OrderItem(11, 3, 1_000m),
                        new OrderItem(15, 2, 499.99m)
                    }),
                new Order(8, 103, createdAt.AddDays(7),
                    new OrderItem[]
                    {
                        new OrderItem(4, 2, 3_500m),
                        new OrderItem(12, 1, 1_000m),
                        new OrderItem(18, 2, 3_000m)
                    })
            };
        }
    }
}
