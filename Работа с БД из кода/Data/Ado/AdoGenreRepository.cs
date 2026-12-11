using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы Genres.
/// </summary>
public sealed class AdoGenreRepository :
    AdoRepository<Genre>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoGenreRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            GenreId, Name
        FROM dbo.Genres
        ORDER BY GenreId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            GenreId, Name
        FROM dbo.Genres
        WHERE GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.Genres
        (
            Name
        )
        OUTPUT
            INSERTED.GenreId, INSERTED.Name
        VALUES
        (
            @Name
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.Genres
        SET Name = @Name
        WHERE GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.Genres
        WHERE GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyGenreId", SqlDbType.Int)
            .Value = (int)key[0];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        Genre entity)
    {
        command.Parameters.Add(
            "@Name", SqlDbType.NVarChar, 50)
            .Value = entity.Name;
    }

    /// <inheritdoc />
    protected override Genre ReadEntity(
        SqlDataReader reader)
    {
        return new Genre
        {
            GenreId = reader.GetInt32(0),
            Name = reader.GetString(1)
        };
    }
}
