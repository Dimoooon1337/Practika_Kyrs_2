using System;

namespace Practice.OrderProcessing
{
    /// <summary>
    /// Содержит результат обработки заказа.
    /// </summary>
    public sealed class OrderProcessedEventArgs : EventArgs
    {
        /// <summary>
        /// Создаёт данные события обработки заказа.
        /// </summary>
        /// <param name="orderId">Номер заказа.</param>
        /// <param name="total">Итоговая стоимость.</param>
        /// <param name="processedItemsCount">
        /// Количество обработанных товарных позиций.
        /// </param>
        /// <param name="processedAt">Время обработки.</param>
        public OrderProcessedEventArgs(
            int orderId,
            decimal total,
            int processedItemsCount,
            DateTimeOffset processedAt)
        {
            OrderId = orderId;
            Total = total;
            ProcessedItemsCount = processedItemsCount;
            ProcessedAt = processedAt;
        }

        /// <summary>
        /// Получает номер заказа.
        /// </summary>
        public int OrderId
        {
            get;
        }

        /// <summary>
        /// Получает итоговую стоимость заказа.
        /// </summary>
        public decimal Total
        {
            get;
        }

        /// <summary>
        /// Получает количество обработанных позиций.
        /// </summary>
        public int ProcessedItemsCount
        {
            get;
        }

        /// <summary>
        /// Получает время завершения обработки.
        /// </summary>
        public DateTimeOffset ProcessedAt
        {
            get;
        }
    }
}
