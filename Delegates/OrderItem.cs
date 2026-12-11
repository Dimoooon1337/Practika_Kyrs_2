namespace Practice.OrderProcessing
{
    /// <summary>
    /// Представляет товарную позицию заказа.
    /// </summary>
    public sealed class OrderItem
    {
        /// <summary>
        /// Создаёт товарную позицию.
        /// </summary>
        /// <param name="name">Название товара.</param>
        /// <param name="price">Цена единицы товара.</param>
        /// <param name="quantity">Количество единиц.</param>
        public OrderItem(
            string name,
            decimal price,
            int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        /// <summary>
        /// Получает название товара.
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// Получает цену единицы товара.
        /// </summary>
        public decimal Price
        {
            get;
        }

        /// <summary>
        /// Получает количество единиц товара.
        /// </summary>
        public int Quantity
        {
            get;
        }
    }
}
