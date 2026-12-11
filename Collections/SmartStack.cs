using System;
using System.Collections;
using System.Collections.Generic;

namespace Practice.Collections
{
    /// <summary>
    /// Стек на основе обычного массива.
    /// </summary>
    /// <typeparam name="T">Тип элементов стека.</typeparam>
    public class SmartStack<T> : IEnumerable<T>
    {
        /// <summary>
        /// Задаёт ёмкость по умолчанию.
        /// </summary>
        private const int DefaultCapacity = 4;

        /// <summary>
        /// Хранит элементы от основания к вершине.
        /// </summary>
        private T[] _items;

        /// <summary>
        /// Хранит количество элементов стека.
        /// </summary>
        private int _count;

        /// <summary>
        /// Создаёт пустой стек ёмкостью четыре элемента.
        /// </summary>
        public SmartStack() : this(DefaultCapacity)
        {
        }

        /// <summary>
        /// Создаёт пустой стек указанной ёмкости.
        /// </summary>
        /// <param name="capacity">Начальная ёмкость.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Ёмкость меньше нуля.
        /// </exception>
        public SmartStack(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(capacity),
                    "Ёмкость не может быть отрицательной.");
            }

            _items = new T[capacity];
        }

        /// <summary>
        /// Копирует элементы последовательности в стек.
        /// Последний элемент становится вершиной.
        /// </summary>
        /// <param name="collection">
        /// Исходная последовательность.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Последовательность равна null.
        /// </exception>
        public SmartStack(IEnumerable<T> collection) : this()
        {
            if (collection is null)
            {
                throw new ArgumentNullException(
                    nameof(collection));
            }

            foreach (T item in collection)
            {
                Push(item);
            }

            Array.Resize(ref _items, _count);
        }

        /// <summary>
        /// Получает количество элементов стека.
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Получает длину внутреннего массива.
        /// </summary>
        public int Capacity
        {
            get
            {
                return _items.Length;
            }
        }

        /// <summary>
        /// Добавляет элемент на вершину стека.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Push(T item)
        {
            EnsureCapacity();
            _items[_count] = item;
            _count++;
        }

        /// <summary>
        /// Добавляет элементы последовательности.
        /// Последний элемент становится вершиной.
        /// </summary>
        /// <param name="collection">
        /// Добавляемая последовательность.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Последовательность равна null.
        /// </exception>
        public void PushRange(IEnumerable<T> collection)
        {
            var buffer = new SmartStack<T>(collection);

            for (var index = 0; index < buffer.Count; index++)
            {
                Push(buffer._items[index]);
            }
        }

        /// <summary>
        /// Удаляет и возвращает вершину стека.
        /// </summary>
        /// <returns>Удалённый элемент.</returns>
        /// <exception cref="InvalidOperationException">
        /// Стек пуст.
        /// </exception>
        public T Pop()
        {
            EnsureNotEmpty();
            _count--;

            T item = _items[_count];
            _items[_count] = default!;

            return item;
        }

        /// <summary>
        /// Возвращает вершину стека без удаления.
        /// </summary>
        /// <returns>Элемент на вершине стека.</returns>
        /// <exception cref="InvalidOperationException">
        /// Стек пуст.
        /// </exception>
        public T Peek()
        {
            EnsureNotEmpty();

            return _items[_count - 1];
        }

        /// <summary>
        /// Проверяет наличие элемента в стеке.
        /// </summary>
        /// <param name="item">Искомый элемент.</param>
        /// <returns>
        /// true, если элемент найден; иначе false.
        /// </returns>
        public bool Contains(T item)
        {
            EqualityComparer<T> comparer =
                EqualityComparer<T>.Default;

            for (var index = 0; index < _count; index++)
            {
                if (comparer.Equals(_items[index], item))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Перечисляет элементы от вершины к основанию.
        /// </summary>
        /// <returns>Обобщённый перечислитель стека.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (var index = _count - 1; index >= 0; index--)
            {
                yield return _items[index];
            }
        }

        /// <summary>
        /// Предоставляет необобщённый перечислитель.
        /// </summary>
        /// <returns>Перечислитель элементов стека.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Обеспечивает место для следующего элемента.
        /// </summary>
        private void EnsureCapacity()
        {
            if (_count < Capacity)
            {
                return;
            }

            int newCapacity = Capacity == 0
                ? DefaultCapacity
                : checked(Capacity * 2);

            Array.Resize(ref _items, newCapacity);
        }

        /// <summary>
        /// Проверяет наличие элементов в стеке.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Стек пуст.
        /// </exception>
        private void EnsureNotEmpty()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException(
                    "Стек пуст.");
            }
        }
    }
}
