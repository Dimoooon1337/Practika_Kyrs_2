using System;

namespace Practice.Collections
{
    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        ///работа умного стека.
        /// </summary>
        private static void Main()
        {
            var numbers = new[]
            {
                1,
                2,
                3
            };

            var stack = new SmartStack<int>(numbers);

            stack.Push(4);

            var additionalNumbers = new[]
            {
                5,
                6
            };

            stack.PushRange(additionalNumbers);

            Console.WriteLine($"Количество: {stack.Count}");
            Console.WriteLine($"Ёмкость: {stack.Capacity}");
            Console.WriteLine($"Вершина: {stack.Peek()}");
            Console.WriteLine($"Есть 3: {stack.Contains(3)}");
            Console.WriteLine($"Извлечено: {stack.Pop()}");

            Console.WriteLine("От вершины к основанию:");

            foreach (int number in stack)
            {
                Console.WriteLine(number);
            }
        }
    }
}
