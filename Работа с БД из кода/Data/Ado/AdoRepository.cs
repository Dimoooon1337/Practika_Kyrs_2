using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Управляет выполнением параметризованных ADO.NET-команд.
/// </summary>
/// <typeparam name="TEntity">Тип записи таблицы.</typeparam>
public abstract class AdoRepository<TEntity> :
    ICrudRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Строка подключения, полученная из конфигурации.
    /// </summary>
    private readonly string _connectionString;

    /// <summary>
    /// Сохраняет настройки подключения.
    /// </summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    protected AdoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>SQL чтения всех записей.</summary>
    protected abstract string ListSql
    {
        get;
    }

    /// <summary>SQL поиска по ключу.</summary>
    protected abstract string FindSql
    {
        get;
    }

    /// <summary>SQL вставки с OUTPUT INSERTED.</summary>
    protected abstract string InsertSql
    {
        get;
    }

    /// <summary>SQL изменения записи.</summary>
    protected abstract string UpdateSql
    {
        get;
    }

    /// <summary>SQL удаления записи.</summary>
    protected abstract string DeleteSql
    {
        get;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        using var connection =
            new SqlConnection(_connectionString);
        using var command = new SqlCommand(ListSql, connection);
        await connection.OpenAsync();
        using SqlDataReader reader =
            await command.ExecuteReaderAsync();
        var entities = new List<TEntity>();

        while (await reader.ReadAsync())
        {
            entities.Add(ReadEntity(reader));
        }

        return entities;
    }

    /// <inheritdoc />
    public async Task<TEntity?> FindAsync(object[] key)
    {
        using var connection =
            new SqlConnection(_connectionString);
        using var command = new SqlCommand(FindSql, connection);
        AddKeys(command, key);
        await connection.OpenAsync();
        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        return await reader.ReadAsync()
            ? ReadEntity(reader)
            : null;
    }

    /// <inheritdoc />
    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        using var connection =
            new SqlConnection(_connectionString);
        using var command =
            new SqlCommand(InsertSql, connection);
        AddValues(command, entity);
        await connection.OpenAsync();
        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "INSERT не вернул сохранённую запись.");
        }

        return ReadEntity(reader);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(
        object[] key,
        TEntity entity)
    {
        using var connection =
            new SqlConnection(_connectionString);
        using var command =
            new SqlCommand(UpdateSql, connection);
        AddKeys(command, key);
        AddValues(command, entity);
        await connection.OpenAsync();

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(object[] key)
    {
        using var connection =
            new SqlConnection(_connectionString);
        using var command =
            new SqlCommand(DeleteSql, connection);
        AddKeys(command, key);
        await connection.OpenAsync();

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// Добавляет типизированные параметры ключа.
    /// </summary>
    /// <param name="command">Команда SQL.</param>
    /// <param name="key">Значения ключа.</param>
    protected abstract void AddKeys(
        SqlCommand command,
        object[] key);

    /// <summary>
    /// Добавляет типизированные параметры полей.
    /// </summary>
    /// <param name="command">Команда SQL.</param>
    /// <param name="entity">Запись с данными.</param>
    protected abstract void AddValues(
        SqlCommand command,
        TEntity entity);

    /// <summary>Преобразует текущую строку в объект.</summary>
    /// <param name="reader">Читатель результата SQL.</param>
    /// <returns>Запись таблицы.</returns>
    protected abstract TEntity ReadEntity(SqlDataReader reader);
}
