namespace Practice.OrderProcessing
{
    /// <summary>
    /// Рассчитывает итоговую стоимость одной позиции.
    /// </summary>
    /// <param name="item">Исходная товарная позиция.</param>
    /// <param name="transformedUnitPrice">
    /// Преобразованная цена единицы товара.
    /// </param>
    /// <returns>Итоговая стоимость позиции.</returns>
    public delegate decimal ItemTotalCalculator(
        OrderItem item,
        decimal transformedUnitPrice);
}
