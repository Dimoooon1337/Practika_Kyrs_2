namespace Practice.GameLibrary.Data;

/// <summary>
/// Определяет технологию выполнения CRUD.
/// </summary>
public enum DataAccessMode
{
    /// <summary>Параметризованные команды ADO.NET.</summary>
    Ado = 1,

    /// <summary>Entity Framework Core.</summary>
    EntityFramework = 2
}
