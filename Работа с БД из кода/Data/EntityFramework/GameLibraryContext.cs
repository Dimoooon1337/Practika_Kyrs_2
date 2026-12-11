using Microsoft.EntityFrameworkCore;

namespace Practice.GameLibrary.Data.Ef;

/// <summary>
/// Сопоставляет модели с существующей GameLibraryPractice.
/// </summary>
public sealed class GameLibraryContext : DbContext
{
    /// <summary>
    /// Создаёт контекст с заданным поставщиком БД.
    /// </summary>
    /// <param name="options">Настройки контекста.</param>
    public GameLibraryContext(
        DbContextOptions<GameLibraryContext> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GameLibraryContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
