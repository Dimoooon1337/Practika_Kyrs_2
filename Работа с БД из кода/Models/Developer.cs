namespace Practice.GameLibrary.Models;

/// <summary>
/// Представляет запись таблицы Developers.
/// </summary>
public sealed class Developer : IEntity
{
    /// <summary>Идентификатор разработчика.</summary>
    public int DeveloperId
    {
        get;
        set;
    }

    /// <summary>Название студии.</summary>
    public string Name
    {
        get;
        set;
    } = string.Empty;

    /// <summary>Страна студии; может отсутствовать.</summary>
    public string? Country
    {
        get;
        set;
    }

    /// <inheritdoc />
    public object[] GetKey()
    {
        return [DeveloperId];
    }
}
