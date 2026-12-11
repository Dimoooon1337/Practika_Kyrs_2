using Microsoft.EntityFrameworkCore;
using Practice.GameLibrary.ConsoleUi.Editors;
using Practice.GameLibrary.Data;
using Practice.GameLibrary.Data.Ado;
using Practice.GameLibrary.Data.Ef;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Собирает меню из редакторов и выбранных репозиториев.
/// </summary>
public sealed class TableMenuFactory
{
    /// <summary>Строка подключения к общей БД.</summary>
    private readonly string _connectionString;

    /// <summary>Создаёт фабрику меню.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public TableMenuFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>Создаёт меню всех шести таблиц.</summary>
    /// <param name="mode">Технология доступа.</param>
    /// <returns>Меню таблиц в порядке зависимостей.</returns>
    public IReadOnlyList<ITableMenu> Create(DataAccessMode mode)
    {
        return
        [
            CreateMenu(mode, "Разработчики",
                new AdoDeveloperRepository(_connectionString),
                new DeveloperEditor()),
            CreateMenu(mode, "Жанры",
                new AdoGenreRepository(_connectionString),
                new GenreEditor()),
            CreateMenu(mode, "Игры",
                new AdoGameRepository(_connectionString),
                new GameEditor()),
            CreateMenu(mode, "Игроки",
                new AdoPlayerRepository(_connectionString),
                new PlayerEditor()),
            CreateMenu(mode, "Жанры игр",
                new AdoGameGenreRepository(_connectionString),
                new GameGenreEditor()),
            CreateMenu(mode, "Библиотеки игроков",
                new AdoLibraryEntryRepository(_connectionString),
                new LibraryEntryEditor())
        ];
    }

    /// <summary>
    /// Подбирает реализацию общего контракта CRUD.
    /// </summary>
    /// <typeparam name="TEntity">Тип записи.</typeparam>
    /// <param name="mode">Технология доступа.</param>
    /// <param name="ado">Репозиторий ADO.NET.</param>
    /// <param name="title">Название таблицы.</param>
    /// <param name="editor">Редактор записи.</param>
    /// <returns>Меню таблицы.</returns>
    private ITableMenu CreateMenu<TEntity>(
        DataAccessMode mode,
        string title,
        ICrudRepository<TEntity> ado,
        ITableEditor<TEntity> editor)
        where TEntity : class, IEntity
    {
        ICrudRepository<TEntity> repository =
            mode == DataAccessMode.Ado
                ? ado
                : new EfRepository<TEntity>(CreateContext);

        return new CrudMenu<TEntity>(title, repository, editor);
    }

    /// <summary>
    /// Настраивает отдельный контекст SQL Server.
    /// </summary>
    /// <returns>Новый контекст EF Core.</returns>
    private GameLibraryContext CreateContext()
    {
        var builder =
            new DbContextOptionsBuilder<GameLibraryContext>();
        builder.UseSqlServer(
            _connectionString,
            options => options.UseCompatibilityLevel(130));

        return new GameLibraryContext(builder.Options);
    }
}
