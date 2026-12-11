using System.Data;
using Microsoft.Data.SqlClient;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ado;

/// <summary>
/// Содержит SQL и сопоставление таблицы Developers.
/// </summary>
public sealed class AdoDeveloperRepository :
    AdoRepository<Developer>
{
    /// <summary>Настраивает доступ к таблице.</summary>
    /// <param name="connectionString">
    /// Строка подключения.
    /// </param>
    public AdoDeveloperRepository(string connectionString)
        : base(connectionString)
    {
    }

    /// <inheritdoc />
    protected override string ListSql => """
        SELECT
            DeveloperId, Name, Country
        FROM dbo.Developers
        ORDER BY DeveloperId;
        """;

    /// <inheritdoc />
    protected override string FindSql => """
        SELECT
            DeveloperId, Name, Country
        FROM dbo.Developers
        WHERE DeveloperId = @KeyDeveloperId;
        """;

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO dbo.Developers
        (
            Name, Country
        )
        OUTPUT
            INSERTED.DeveloperId, INSERTED.Name, INSERTED.Country
        VALUES
        (
            @Name, @Country
        );
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE dbo.Developers
        SET Name = @Name,
            Country = @Country
        WHERE DeveloperId = @KeyDeveloperId;
        """;

    /// <inheritdoc />
    protected override string DeleteSql => """
        DELETE FROM dbo.Developers
        WHERE DeveloperId = @KeyDeveloperId;
        """;

    /// <inheritdoc />
    protected override void AddKeys(
        SqlCommand command,
        object[] key)
    {
        command.Parameters.Add(
            "@KeyDeveloperId", SqlDbType.Int)
            .Value = (int)key[0];
    }

    /// <inheritdoc />
    protected override void AddValues(
        SqlCommand command,
        Developer entity)
    {
        command.Parameters.Add(
            "@Name", SqlDbType.NVarChar, 100)
            .Value = entity.Name;

        command.Parameters.Add(
            "@Country", SqlDbType.NVarChar, 60)
            .Value = (object?)entity.Country ?? DBNull.Value;
    }

    /// <inheritdoc />
    protected override Developer ReadEntity(
        SqlDataReader reader)
    {
        return new Developer
        {
            DeveloperId = reader.GetInt32(0),
            Name = reader.GetString(1),
            Country = reader.IsDBNull(2)
                ? null : reader.GetString(2)
        };
    }
}
