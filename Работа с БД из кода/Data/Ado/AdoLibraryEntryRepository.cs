using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы LibraryEntries.
/// </summary>
public sealed class AdoLibraryEntryRepository :
    AdoRepository<LibraryEntry>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoLibraryEntryRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            PlayerId, GameId, PurchasedAt, PurchasePrice,
            PlayTimeHours, IsCompleted
        FROM dbo.LibraryEntries
        ORDER BY PlayerId, GameId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            PlayerId, GameId, PurchasedAt, PurchasePrice,
            PlayTimeHours, IsCompleted
        FROM dbo.LibraryEntries
        WHERE PlayerId = @KeyPlayerId
          AND GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.LibraryEntries
        (
            PlayerId, GameId, PurchasedAt, PurchasePrice,
            PlayTimeHours, IsCompleted
        )
        OUTPUT
            INSERTED.PlayerId, INSERTED.GameId,
            INSERTED.PurchasedAt,
            INSERTED.PurchasePrice, INSERTED.PlayTimeHours,
            INSERTED.IsCompleted
        VALUES
        (
            @PlayerId, @GameId, @PurchasedAt, @PurchasePrice,
            @PlayTimeHours, @IsCompleted
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.LibraryEntries
        SET PlayerId = @PlayerId,
            GameId = @GameId,
            PurchasedAt = @PurchasedAt,
            PurchasePrice = @PurchasePrice,
            PlayTimeHours = @PlayTimeHours,
            IsCompleted = @IsCompleted
        WHERE PlayerId = @KeyPlayerId
          AND GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.LibraryEntries
        WHERE PlayerId = @KeyPlayerId
          AND GameId = @KeyGameId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyPlayerId", SqlDbType.UniqueIdentifier)
            .Value = (Guid)key[0];

        command.Parameters.Add(
            "@KeyGameId", SqlDbType.Int)
            .Value = (int)key[1];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        LibraryEntry entity)
    {
        command.Parameters.Add(
            "@PlayerId", SqlDbType.UniqueIdentifier)
            .Value = entity.PlayerId;

        command.Parameters.Add(
            "@GameId", SqlDbType.Int)
            .Value = entity.GameId;

        command.Parameters.Add(
            "@PurchasedAt", SqlDbType.DateTime2)
            .Value = entity.PurchasedAt;
        command.Parameters["@PurchasedAt"].Scale = 0;

        command.Parameters.Add(
            "@PurchasePrice", SqlDbType.Decimal)
            .Value = entity.PurchasePrice;
        command.Parameters["@PurchasePrice"].Precision = 10;
        command.Parameters["@PurchasePrice"].Scale = 2;

        command.Parameters.Add(
            "@PlayTimeHours", SqlDbType.Decimal)
            .Value = entity.PlayTimeHours;
        command.Parameters["@PlayTimeHours"].Precision = 10;
        command.Parameters["@PlayTimeHours"].Scale = 2;

        command.Parameters.Add(
            "@IsCompleted", SqlDbType.Bit)
            .Value = entity.IsCompleted;
    }

    /// <inheritdoc />
    protected override LibraryEntry ReadEntity(
        SqlDataReader reader)
    {
        return new LibraryEntry
        {
            PlayerId = reader.GetGuid(0),
            GameId = reader.GetInt32(1),
            PurchasedAt = reader.GetDateTime(2),
            PurchasePrice = reader.GetDecimal(3),
            PlayTimeHours = reader.GetDecimal(4),
            IsCompleted = reader.GetBoolean(5)
        };
    }
}
