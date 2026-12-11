using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы Players.
/// </summary>
public sealed class AdoPlayerRepository :
    AdoRepository<Player>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoPlayerRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            PlayerId, Username, RegisteredAt, IsActive
        FROM dbo.Players
        ORDER BY PlayerId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            PlayerId, Username, RegisteredAt, IsActive
        FROM dbo.Players
        WHERE PlayerId = @KeyPlayerId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.Players
        (
            Username, RegisteredAt, IsActive
        )
        OUTPUT
            INSERTED.PlayerId, INSERTED.Username,
            INSERTED.RegisteredAt, INSERTED.IsActive
        VALUES
        (
            @Username, @RegisteredAt, @IsActive
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.Players
        SET Username = @Username,
            RegisteredAt = @RegisteredAt,
            IsActive = @IsActive
        WHERE PlayerId = @KeyPlayerId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.Players
        WHERE PlayerId = @KeyPlayerId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyPlayerId", SqlDbType.UniqueIdentifier)
            .Value = (Guid)key[0];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        Player entity)
    {
        command.Parameters.Add(
            "@Username", SqlDbType.NVarChar, 40)
            .Value = entity.Username;

        command.Parameters.Add(
            "@RegisteredAt", SqlDbType.DateTime2)
            .Value = entity.RegisteredAt;
        command.Parameters["@RegisteredAt"].Scale = 0;

        command.Parameters.Add(
            "@IsActive", SqlDbType.Bit)
            .Value = entity.IsActive;
    }

    /// <inheritdoc />
    protected override Player ReadEntity(
        SqlDataReader reader)
    {
        return new Player
        {
            PlayerId = reader.GetGuid(0),
            Username = reader.GetString(1),
            RegisteredAt = reader.GetDateTime(2),
            IsActive = reader.GetBoolean(3)
        };
    }
}
