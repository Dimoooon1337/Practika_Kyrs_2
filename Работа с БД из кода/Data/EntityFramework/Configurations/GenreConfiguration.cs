using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Practice.GameLibrary.Models;

namespace Practice.GameLibrary.Data.Ef.Configurations;

/// <summary>
/// Настраивает соответствие существующей таблице Genres.
/// </summary>
public sealed class GenreConfiguration :
    IEntityTypeConfiguration<Genre>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("Genres", "dbo");

        builder.HasKey(entity => entity.GenreId);

        builder.Property(entity => entity.GenreId)
            .UseIdentityColumn();

        builder.Property(entity => entity.Name)
            .HasMaxLength(50)
            .IsUnicode()
            .IsRequired();

        builder.HasIndex(entity => entity.Name)
            .IsUnique()
            .HasDatabaseName("UQ_Genres_Name");
    }
}
