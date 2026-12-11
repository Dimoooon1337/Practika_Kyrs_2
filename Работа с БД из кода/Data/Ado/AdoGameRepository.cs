using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы Games.
/// </summary>
public sealed class AdoGameRepository :
    AdoRepository<Game>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoGameRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            GameId, DeveloperId, Title, Price, ReleasedAt,
            IsAvailable
        FROM dbo.Games
        ORDER BY GameId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            GameId, DeveloperId, Title, Price, ReleasedAt,
            IsAvailable
        FROM dbo.Games
        WHERE GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.Games
        (
            DeveloperId, Title, Price, ReleasedAt, IsAvailable
        )
        OUTPUT
            INSERTED.GameId, INSERTED.DeveloperId,
            INSERTED.Title,
            INSERTED.Price, INSERTED.ReleasedAt,
            INSERTED.IsAvailable
        VALUES
        (
            @DeveloperId, @Title, @Price, @ReleasedAt,
            @IsAvailable
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.Games
        SET DeveloperId = @DeveloperId,
            Title = @Title,
            Price = @Price,
            ReleasedAt = @ReleasedAt,
            IsAvailable = @IsAvailable
        WHERE GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.Games
        WHERE GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyGameId", SqlDbType.Int)
            .Value = (int)key[0];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        Game entity)
    {
        command.Parameters.Add(
            "@DeveloperId", SqlDbType.Int)
            .Value = entity.DeveloperId;

        command.Parameters.Add(
            "@Title", SqlDbType.NVarChar, 120)
            .Value = entity.Title;

        command.Parameters.Add(
            "@Price", SqlDbType.Decimal)
            .Value = entity.Price;
        command.Parameters["@Price"].Precision = 10;
        command.Parameters["@Price"].Scale = 2;

        command.Parameters.Add(
            "@ReleasedAt", SqlDbType.DateTime2)
            .Value = entity.ReleasedAt;
        command.Parameters["@ReleasedAt"].Scale = 0;

        command.Parameters.Add(
            "@IsAvailable", SqlDbType.Bit)
            .Value = entity.IsAvailable;
    }

    /// <inheritdoc />
    protected override Game ReadEntity(
        SqlDataReader reader)
    {
        return new Game
        {
            GameId = reader.GetInt32(0),
            DeveloperId = reader.GetInt32(1),
            Title = reader.GetString(2),
            Price = reader.GetDecimal(3),
            ReleasedAt = reader.GetDateTime(4),
            IsAvailable = reader.GetBoolean(5)
        };
    }
}
