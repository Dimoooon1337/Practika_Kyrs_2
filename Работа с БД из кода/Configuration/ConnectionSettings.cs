using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Practice.GameLibrary.Configuration;

/// <summary>
/// Читает строку подключения стандартными средствами .NET.
/// </summary>
public static class ConnectionSettings
{
    /// <summary>
    /// Загружает JSON и переопределения из среды.
    /// </summary>
    /// <param name="directory">Каталог appsettings.json.</param>
    /// <returns>Проверенная строка подключения.</returns>
    public static string Load(string directory)
    {
        using var configuration = new ConfigurationManager();
        configuration.SetBasePath(directory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();
        string? connectionString =
            configuration.GetConnectionString("GameLibrary");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidDataException(
                "Не задана ConnectionStrings:GameLibrary.");
        }

        var settings =
            new SqlConnectionStringBuilder(connectionString);

        bool hasServer =
            !string.IsNullOrWhiteSpace(settings.DataSource);
        bool hasDatabase =
            !string.IsNullOrWhiteSpace(settings.InitialCatalog);

        if ((!hasServer) || (!hasDatabase))
        {
            throw new InvalidDataException(
                "В строке подключения нужны Server и Database.");
        }

        return connectionString;
    }
}
