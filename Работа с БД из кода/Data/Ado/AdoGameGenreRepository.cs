using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы GameGenres.
/// </summary>
public sealed class AdoGameGenreRepository :
    AdoRepository<GameGenre>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoGameGenreRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            GameId, GenreId
        FROM dbo.GameGenres
        ORDER BY GameId, GenreId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            GameId, GenreId
        FROM dbo.GameGenres
        WHERE GameId = @KeyGameId
          AND GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.GameGenres
        (
            GameId, GenreId
        )
        OUTPUT
            INSERTED.GameId, INSERTED.GenreId
        VALUES
        (
            @GameId, @GenreId
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.GameGenres
        SET GameId = @GameId,
            GenreId = @GenreId
        WHERE GameId = @KeyGameId
          AND GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.GameGenres
        WHERE GameId = @KeyGameId
          AND GenreId = @KeyGenreId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyGameId", SqlDbType.Int)
            .Value = (int)key[0];

        command.Parameters.Add(
            "@KeyGenreId", SqlDbType.Int)
            .Value = (int)key[1];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        GameGenre entity)
    {
        command.Parameters.Add(
            "@GameId", SqlDbType.Int)
            .Value = entity.GameId;

        command.Parameters.Add(
            "@GenreId", SqlDbType.Int)
            .Value = entity.GenreId;
    }

    /// <inheritdoc />
    protected override GameGenre ReadEntity(
        SqlDataReader reader)
    {
        return new GameGenre
        {
            GameId = reader.GetInt32(0),
            GenreId = reader.GetInt32(1)
        };
    }
}
