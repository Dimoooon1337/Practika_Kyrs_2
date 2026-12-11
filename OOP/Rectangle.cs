using System;

namespace Practice.Geometry
{
    /// <summary>
    /// Описывает прямоугольник.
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
        /// Параметр отрицателен или равен NaN.
        /// </exception>
        public Rectangle(
            double left,
            double top,
            double width,
            double height)
        {
            _left = ValidateValue(left, nameof(left));
            _top = ValidateValue(top, nameof(top));
            _width = ValidateValue(width, nameof(width));
            _height = ValidateValue(height, nameof(height));
        }

        /// <summary>
        /// Возвращает или задаёт горизонтальную координату.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно или равно NaN.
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
        /// Значение отрицательно или равно NaN.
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
        /// Значение отрицательно или равно NaN.
        /// </exception>
        public double Width
        {
            get => _width;

            set
            {
                _width = ValidateValue(value, nameof(value));
            }
        }

        /// <summary>
        /// Возвращает или задаёт высоту прямоугольника.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно или равно NaN.
        /// </exception>
        public double Height
        {
            get => _height;

            set
            {
                _height = ValidateValue(value, nameof(value));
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
        /// Проверяет допустимость значения.
        /// </summary>
        /// <param name="value">Проверяемое число.</param>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Проверенное число.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Значение отрицательно или равно NaN.
        /// </exception>
        private static double ValidateValue(
            double value,
            string parameterName)
        {
            if ((double.IsNaN(value)) || (value < 0))
            {
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    value,
                    "Ожидается число не меньше нуля.");
            }

            return value;
        }
    }
}
