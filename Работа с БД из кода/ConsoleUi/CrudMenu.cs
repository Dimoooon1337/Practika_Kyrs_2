using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Practice.GameLibrary.Data;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Организует CRUD-сценарии без SQL и правил отдельных полей.
/// </summary>
/// <typeparam name="TEntity">Тип записи таблицы.</typeparam>
public sealed class CrudMenu<TEntity> : ITableMenu
    where TEntity : class, IEntity
{
    /// <summary>Выбранный способ доступа к данным.</summary>
    private readonly ICrudRepository<TEntity> _repository;

    /// <summary>Ввод и вывод полей конкретной таблицы.</summary>
    private readonly ITableEditor<TEntity> _editor;

    /// <summary>Создаёт меню одной таблицы.</summary>
    /// <param name="title">Название таблицы.</param>
    /// <param name="repository">Доступ к данным.</param>
    /// <param name="editor">Редактор записи.</param>
    public CrudMenu(
        string title,
        ICrudRepository<TEntity> repository,
        ITableEditor<TEntity> editor)
    {
        Title = title;
        _repository = repository;
        _editor = editor;
    }

    /// <inheritdoc />
    public string Title
    {
        get;
    }

    /// <inheritdoc />
    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine($"\n{Title}");
            Console.WriteLine(
                "1 - Все записи; 2 - Найти по ключу");
            Console.WriteLine("3 - Добавить; 4 - Изменить");
            Console.WriteLine("5 - Удалить; 0 - К таблицам");
            int operation = Input.Integer("Действие", 0, 5);

            if (operation == 0)
            {
                return;
            }

            try
            {
                await ExecuteAsync(operation);
            }
            catch (SqlException exception)
            {
                DatabaseErrors.Print(exception);
            }
            catch (DbUpdateException exception)
            {
                DatabaseErrors.Print(exception);
            }
        }
    }

    /// <summary>
    /// Выбирает соответствующий CRUD-сценарий.
    /// </summary>
    /// <param name="operation">Номер действия.</param>
    /// <returns>Задача выполнения операции.</returns>
    private async Task ExecuteAsync(int operation)
    {
        switch (operation)
        {
            case 1:
                await PrintAllAsync();
                break;
            case 2:
                TEntity? found =
                    await _repository.FindAsync(
                        _editor.ReadKey());
                PrintResult(found);
                break;
            case 3:
                TEntity created = await _repository.CreateAsync(
                    _editor.ReadNew());
                Console.WriteLine("Запись добавлена:");
                _editor.Print(created);
                break;
            case 4:
                await UpdateAsync();
                break;
            case 5:
                object[] key = _editor.ReadKey();

                if (Input.Boolean("Подтвердить удаление"))
                {
                    bool deleted =
                        await _repository.DeleteAsync(key);
                    PrintChanged(deleted, "Запись удалена.");
                }

                break;
        }
    }

    /// <summary>Выводит полный список записей.</summary>
    /// <returns>Задача чтения и вывода.</returns>
    private async Task PrintAllAsync()
    {
        IReadOnlyList<TEntity> entities =
            await _repository.GetAllAsync();

        if (entities.Count == 0)
        {
            Console.WriteLine("Таблица пуста.");
        }

        foreach (TEntity entity in entities)
        {
            _editor.Print(entity);
        }
    }

    /// <summary>
    /// Читает запись и сохраняет новые значения.
    /// </summary>
    /// <returns>Задача изменения.</returns>
    private async Task UpdateAsync()
    {
        object[] key = _editor.ReadKey();
        TEntity? entity = await _repository.FindAsync(key);

        if (entity is null)
        {
            Console.WriteLine("Запись не найдена.");

            return;
        }

        Console.WriteLine("Текущие значения:");
        _editor.Print(entity);
        Console.WriteLine("Введите новые значения полей.");
        _editor.Edit(entity);
        bool updated =
            await _repository.UpdateAsync(key, entity);
        PrintChanged(updated, "Запись изменена.");
    }

    /// <summary>Показывает результат поиска.</summary>
    /// <param name="entity">Найденная запись или null.</param>
    private void PrintResult(TEntity? entity)
    {
        if (entity is null)
        {
            Console.WriteLine("Запись не найдена.");

            return;
        }

        _editor.Print(entity);
    }

    /// <summary>
    /// Сообщает результат изменения или удаления.
    /// </summary>
    /// <param name="changed">Найдена ли запись.</param>
    /// <param name="success">Сообщение об успехе.</param>
    private static void PrintChanged(
        bool changed,
        string success)
    {
        Console.WriteLine(
            changed ? success : "Запись не найдена.");
    }
}
