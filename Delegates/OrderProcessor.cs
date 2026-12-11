using System;
using System.Collections.Generic;

namespace Practice.OrderProcessing
{
    /// <summary>
    /// Обрабатывает товарные позиции заказа.
    /// </summary>
    public sealed class OrderProcessor
    {
        /// <summary>
        /// Возникает после успешной обработки заказа.
        /// </summary>
        public event EventHandler<OrderProcessedEventArgs>?
            OrderProcessed;

        /// <summary>
        /// Проверяет, фильтрует и рассчитывает заказ.
        /// </summary>
        /// <param name="orderId">Положительный номер заказа.</param>
        /// <param name="items">Товарные позиции заказа.</param>
        /// <param name="shouldProcess">Предикат отбора.</param>
        /// <param name="transformPrice">
        /// Преобразование цены единицы товара.
        /// </param>
        /// <param name="calculateItemTotal">
        /// Расчёт итоговой стоимости позиции.
        /// </param>
        /// <param name="log">Необязательный журнал.</param>
        /// <returns>Итоговая стоимость заказа.</returns>
        public decimal Process(
            int orderId,
            IEnumerable<OrderItem> items,
            Predicate<OrderItem> shouldProcess,
            Func<decimal, decimal> transformPrice,
            ItemTotalCalculator calculateItemTotal,
            Action<string>? log = null)
        {
            if (orderId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(orderId),
                    orderId,
                    "Номер заказа должен быть положительным.");
            }

            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(shouldProcess);
            ArgumentNullException.ThrowIfNull(transformPrice);
            ArgumentNullException.ThrowIfNull(
                calculateItemTotal);

            log?.Invoke($"Начало обработки заказа №{orderId}.");

            var total = 0m;
            var processedItemsCount = 0;

            foreach (OrderItem item in items)
            {
                ValidateItem(item);

                if (!shouldProcess(item))
                {
                    log?.Invoke(
                        $"Исключён товар: {item.Name}.");

                    continue;
                }

                decimal transformedUnitPrice =
                    transformPrice(item.Price);

                log?.Invoke(
                    $"Цена «{item.Name}»: " +
                    $"{item.Price:F2} → " +
                    $"{transformedUnitPrice:F2}.");

                decimal itemTotal = calculateItemTotal(
                    item,
                    transformedUnitPrice);

                log?.Invoke(
                    $"Стоимость «{item.Name}» " +
                    $"({item.Quantity} шт.): {itemTotal:F2}.");

                total += itemTotal;
                processedItemsCount++;
            }

            var eventArgs = new OrderProcessedEventArgs(
                orderId,
                total,
                processedItemsCount,
                DateTimeOffset.Now);

            log?.Invoke(
                $"Завершена обработка заказа №{orderId}. " +
                $"Позиций: {processedItemsCount}. " +
                $"Итого: {total:F2}.");

            OnOrderProcessed(eventArgs);

            return total;
        }

        /// <summary>
        /// Проверяет исходные данные товарной позиции.
        /// </summary>
        /// <param name="item">Проверяемая позиция.</param>
        private static void ValidateItem(OrderItem item)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (item.Price < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(item),
                    item.Price,
                    "Цена товара не может быть отрицательной.");
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(item),
                    item.Quantity,
                    "Количество должно быть положительным.");
            }
        }

        /// <summary>
        /// Уведомляет подписчиков об обработке заказа.
        /// </summary>
        /// <param name="eventArgs">Результат обработки.</param>
        private void OnOrderProcessed(
            OrderProcessedEventArgs eventArgs)
        {
            OrderProcessed?.Invoke(this, eventArgs);
        }
    }
}
