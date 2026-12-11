using System;

namespace Practice.Geometry
{
    /// <summary>
    /// Описывает прямоугольник с проверяемыми параметрами.
    /// </summary>
    public sealed class Rectangle
    {
        /// <summary>
        /// Хранит горизонтальную координату.
        /// </summary>
        private double _left;

        /// <summary>
        /// Хранит вертикальную координату левого верхнего угла.
        /// </summary>
        private double _top;

        /// <summary>
        /// Хранит ширину прямоугольника.
        /// </summary>
        private double _width;

        /// <summary>
        /// Хранит высоту прямоугольника.
        /// </summary>
        private double _height;

        /// <summary>
        /// Создаёт прямоугольник с указанными параметрами.
        /// </summary>
        /// <param name="left">Горизонтальная координата.</param>
        /// <param name="top">Вертикальная координата.</param>
        /// <param name="width">Ширина прямоугольника.</param>
        /// <param name="height">Высота прямоугольника.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Параметр отрицателен, бесконечен или равен NaN.
        /// Также запрещены размеры с переполнением вычислений.
        /// </exception>
        public Rectangle(
            double left,
            double top,
            double width,
            double height)
        {
            _left = ValidateValue(left, nameof(left));
            _top = ValidateValue(top, nameof(top));
            _width = ValidateSize(width, 0, nameof(width));
            _height = ValidateSize(
                height,
                _width,
                nameof(height));
        }

        /// <summary>
        /// Возвращает или задаёт горизонтальную координату.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно, бесконечно или равно NaN.
        /// </exception>
        public double Left
        {
            get => _left;

            set
            {
                _left = ValidateValue(value, nameof(value));
            }
        }

        /// <summary>
        /// Возвращает или задаёт вертикальную координату.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно, бесконечно или равно NaN.
        /// </exception>
        public double Top
        {
            get => _top;

            set
            {
                _top = ValidateValue(value, nameof(value));
            }
        }

        /// <summary>
        /// Возвращает или задаёт ширину прямоугольника.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно, бесконечно или равно NaN.
        /// Также запрещены размеры с переполнением вычислений.
        /// </exception>
        public double Width
        {
            get => _width;

            set
            {
                _width = ValidateSize(
                    value,
                    _height,
                    nameof(value));
            }
        }

        /// <summary>
        /// Возвращает или задаёт высоту прямоугольника.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно, бесконечно или равно NaN.
        /// Также запрещены размеры с переполнением вычислений.
        /// </exception>
        public double Height
        {
            get => _height;

            set
            {
                _height = ValidateSize(
                    value,
                    _width,
                    nameof(value));
            }
        }

        /// <summary>
        /// Возвращает периметр прямоугольника.
        /// </summary>
        public double Perimeter => 2 * (Width + Height);

        /// <summary>
        /// Возвращает площадь прямоугольника.
        /// </summary>
        public double Area => Width * Height;

        /// <summary>
        /// Проверяет размер и отсутствие переполнения.
        /// </summary>
        /// <param name="value">Проверяемый размер.</param>
        /// <param name="otherSize">Второй размер.</param>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Проверенный размер.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Размер некорректен или вычисления переполняются.
        /// </exception>
        private static double ValidateSize(
            double value,
            double otherSize,
            string parameterName)
        {
            double validatedSize = ValidateValue(
                value,
                parameterName);
            double area = validatedSize * otherSize;
            double perimeter = 2 * (validatedSize + otherSize);

            if ((!double.IsFinite(area)) ||
                (!double.IsFinite(perimeter)))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    value,
                    "Размеры приводят к переполнению double.");
            }

            return validatedSize;
        }

        /// <summary>
        /// Проверяет, что число конечно и неотрицательно.
        /// </summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Проверенное число.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно, бесконечно или равно NaN.
        /// </exception>
        private static double ValidateValue(
            double value,
            string parameterName)
        {
            if ((!double.IsFinite(value)) || (value < 0))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    value,
                    "Ожидается конечное число не меньше нуля.");
            }

            return value;
        }
    }
}
