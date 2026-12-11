using System;
using System.Globalization;
using System.Text;

namespace Practice.Geometry
{
    /// <summary>
    /// Демонстрирует работу с прямоугольником.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Создаёт прямоугольник по введённым параметрам.
        /// </summary>
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine(
                "Введите параметры прямоугольника.");

            double left;
            double top;
            double width;
            double height;

            if ((!TryReadNumber("Координата X: ", out left)) ||
                (!TryReadNumber("Координата Y: ", out top)) ||
                (!TryReadNumber("Ширина: ", out width)) ||
                (!TryReadNumber("Высота: ", out height)))
            {
                Console.WriteLine("Ввод завершён.");
                return;
            }

            var rectangle = new Rectangle(
                left,
                top,
                width,
                height);

            PrintRectangle(rectangle);
        }

        /// <summary>
        /// Запрашивает неотрицательное число.
        /// </summary>
        /// <param name="prompt">Приглашение к вводу.</param>
        /// <param name="value">Введённое число.</param>
        /// <returns>
        /// true при успехе, false при завершении ввода.
        /// </returns>
        private static bool TryReadNumber(
            string prompt,
            out double value)
        {
            value = 0;

            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input is null)
                {
                    return false;
                }

                bool isNumber = double.TryParse(
                    input.Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out value);

                if ((!isNumber) ||
                    (double.IsNaN(value)) ||
                    (value < 0))
                {
                    Console.WriteLine(
                        "Введите число не меньше нуля.");
                    continue;
                }

                return true;
            }
        }

        /// <summary>
        /// Выводит параметры, периметр и площадь прямоугольника.
        /// </summary>
        /// <param name="rectangle">
        /// Выводимый прямоугольник.
        /// </param>
        private static void PrintRectangle(Rectangle rectangle)
        {
            Console.WriteLine();
            Console.WriteLine("Прямоугольник:");
            Console.WriteLine(
                "Левый верхний угол: " +
                $"({rectangle.Left}; {rectangle.Top})");
            Console.WriteLine($"Ширина: {rectangle.Width}");
            Console.WriteLine($"Высота: {rectangle.Height}");
            Console.WriteLine(
                $"Периметр: {rectangle.Perimeter}");
            Console.WriteLine($"Площадь: {rectangle.Area}");
        }
    }
}
