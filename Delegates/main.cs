using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.OrderProcessing
{
    /// <summary>
    /// Демонстрирует обработку заказов и работу делегатов.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Создаёт заказы и настраивает их обработку.
        /// </summary>
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var items = new OrderItem[]
            {
                new OrderItem("Клавиатура", 3000m, 1),
                new OrderItem("Мышь", 1500m, 2),
                new OrderItem("Запрещённый товар", 500m, 1)
            };

            var processor = new OrderProcessor();
            var journal = new List<string>();

            Action<string> log = Console.WriteLine;
            log += journal.Add;

            Predicate<OrderItem> shouldProcess = static item =>
                item.Name != "Запрещённый товар";

            var discount = 0.10m;

            // Замыкание использует текущее значение скидки.
            Func<decimal, decimal> transformPrice = price =>
                decimal.Round(
                    price * (1m - discount),
                    2,
                    MidpointRounding.AwayFromZero);

            ItemTotalCalculator calculateItemTotal =
                static (item, transformedUnitPrice) =>
                    transformedUnitPrice * item.Quantity;

            Func<int, decimal> processOrder = orderId =>
                processor.Process(
                    orderId,
                    items,
                    shouldProcess,
                    transformPrice,
                    calculateItemTotal,
                    log);

            EventHandler<OrderProcessedEventArgs> faultyHandler =
                static (sender, eventArgs) =>
                {
                    throw new InvalidOperationException(
                        "Сервис уведомлений недоступен.");
                };

            processor.OrderProcessed += PrintOrder;
            processor.OrderProcessed += NotifyWarehouse;

            try
            {
                decimal firstTotal = processOrder(1);

                Console.WriteLine(
                    $"Итог первого заказа: {firstTotal:F2}.");

                discount = 0.20m;

                processor.OrderProcessed -= NotifyWarehouse;
                processor.OrderProcessed += faultyHandler;
                processor.OrderProcessed += NotifyWarehouse;

                try
                {
                    processOrder(2);
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(
                        "Ошибка подписчика: " +
                        exception.Message);
                    Console.WriteLine(
                        "Следующий подписчик не был вызван.");
                }
                finally
                {
                    processor.OrderProcessed -= faultyHandler;
                }

                processor.OrderProcessed -= PrintOrder;

                decimal thirdTotal = processOrder(3);

                Console.WriteLine(
                    $"Итог третьего заказа: {thirdTotal:F2}.");
            }
            finally
            {
                processor.OrderProcessed -= faultyHandler;
                processor.OrderProcessed -= PrintOrder;
                processor.OrderProcessed -= NotifyWarehouse;
            }

            Console.WriteLine(
                $"Записей в журнале: {journal.Count}.");
        }

        /// <summary>
        /// Выводит результат обработки заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="eventArgs">Результат обработки.</param>
        private static void PrintOrder(
            object? sender,
            OrderProcessedEventArgs eventArgs)
        {
            Console.WriteLine(
                $"Заказ №{eventArgs.OrderId}: " +
                $"итого {eventArgs.Total:F2}, " +
                $"позиций {eventArgs.ProcessedItemsCount}.");

            Console.WriteLine(
                $"Время обработки: {eventArgs.ProcessedAt:O}.");
        }

        /// <summary>
        /// Уведомляет склад об обработанном заказе.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="eventArgs">Результат обработки.</param>
        private static void NotifyWarehouse(
            object? sender,
            OrderProcessedEventArgs eventArgs)
        {
            Console.WriteLine(
                $"Склад получил заказ №{eventArgs.OrderId}.");
        }
    }
}
