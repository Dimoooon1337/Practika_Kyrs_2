using Microsoft.EntityFrameworkCore;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef;

/// <summary>
/// Выполняет CRUD средствами Entity Framework Core.
/// </summary>
/// <typeparam name="TEntity">Тип записи таблицы.</typeparam>
public sealed class EfRepository<TEntity> :
    ICrudRepository<TEntity>
    where TEntity : class, IEntity
{
    /// <summary>
    /// Фабрика отдельного контекста на операцию.
    /// </summary>
    private readonly Func<GameLibraryContext> _createContext;

    /// <summary>
    /// Сохраняет фабрику контекстов.
    /// </summary>
    /// <param name="createContext">Фабрика контекста.</param>
    public EfRepository(
        Func<GameLibraryContext> createContext)
    {
        _createContext = createContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TEntity>> GetAllAsync()
    {
        await using GameLibraryContext context =
            _createContext();

        return await context.Set<TEntity>()
            .AsNoTracking()
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<TEntity?> FindAsync(object[] key)
    {
        await using GameLibraryContext context =
            _createContext();

        return await context.Set<TEntity>().FindAsync(key);
    }

    /// <inheritdoc />
    public async Task<TEntity> CreateAsync(TEntity entity)
    {
        await using GameLibraryContext context =
            _createContext();
        context.Set<TEntity>().Add(entity);
        await context.SaveChangesAsync();

        return entity;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(
        object[] key,
        TEntity entity)
    {
        await using GameLibraryContext context =
            _createContext();
        TEntity? stored =
            await context.Set<TEntity>().FindAsync(key);

        if (stored is null)
        {
            return false;
        }

        if (key.SequenceEqual(entity.GetKey()))
        {
            context.Entry(stored).CurrentValues
                .SetValues(entity);
        }
        else
        {
            // Ключ связи меняется удалением и вставкой.
            // SaveChanges выполняет их в одной транзакции.
            context.Set<TEntity>().Remove(stored);
            context.Set<TEntity>().Add(entity);
        }

        await context.SaveChangesAsync();

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(object[] key)
    {
        await using GameLibraryContext context =
            _createContext();
        TEntity? stored =
            await context.Set<TEntity>().FindAsync(key);

        if (stored is null)
        {
            return false;
        }

        context.Set<TEntity>().Remove(stored);
        await context.SaveChangesAsync();

        return true;
    }
}
